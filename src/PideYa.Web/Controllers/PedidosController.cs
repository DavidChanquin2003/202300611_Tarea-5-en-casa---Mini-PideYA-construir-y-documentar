using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PideYa.Application.Interfaces;
using PideYa.Domain;
using PideYa.Web.Models;

namespace PideYa.Web.Controllers;

[Authorize]
public class PedidosController(
    IPedidoService pedidos,
    IMenuService menu)
    : Controller
{
    // GET /Pedidos/MisPedidos (HU-05)
    [HttpGet]
    public async Task<IActionResult> MisPedidos()
    {
        var carne = User.Identity!.Name!;
        var lista = await pedidos.DelDiaAsync(carne);

        var vm = lista
            .OrderByDescending(p => p.Fecha)
            .Select(p => new MisPedidosItemVm
            {
                PedidoId = p.Id,
                Fecha = p.Fecha,
                Estado = p.Estado.ToString(),
                Total = p.Total(),
                PuedeRecoger = p.Estado == EstadoPedido.Listo,
                CantidadArticulos = p.Lineas.Sum(l => l.Cantidad)
            })
            .ToList();

        return View(vm);
    }

    // GET /Pedidos/Crear (HU-01)
    [HttpGet]
    public async Task<IActionResult> Crear(int? productoId = null)
    {
        await CargarProductosActivosAsync(productoId);
        return View(new CrearPedidoVm { ProductoId = productoId ?? 0 });
    }

    // POST /Pedidos/Crear (HU-01 - PRG)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CrearPedidoVm vm)
    {
        if (!ModelState.IsValid)
        {
            await CargarProductosActivosAsync(vm.ProductoId);
            return View(vm);
        }

        try
        {
            var id = await pedidos.CrearAsync(
                User.Identity!.Name!,
                vm.ProductoId,
                vm.Cantidad);

            TempData["MensajeExito"] = $"Pedido #{id} creado correctamente.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CargarProductosActivosAsync(vm.ProductoId);
            return View(vm);
        }
    }

    // GET /Pedidos/Detalle/5
    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        var pedido = await pedidos.BuscarAsync(id);
        if (pedido is null)
        {
            return NotFound();
        }

        if (!string.Equals(pedido.Carne, User.Identity!.Name!, StringComparison.OrdinalIgnoreCase))
        {
            return Forbid();
        }

        var vm = await ConstruirDetalleVmAsync(pedido, new AgregarLineaVm { PedidoId = pedido.Id });
        return View(vm);
    }

    // POST /Pedidos/AgregarLinea (HU-01 - PRG)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarLinea(AgregarLineaVm vm)
    {
        var pedido = await pedidos.BuscarAsync(vm.PedidoId);
        if (pedido is null)
        {
            return NotFound();
        }

        if (!string.Equals(pedido.Carne, User.Identity!.Name!, StringComparison.OrdinalIgnoreCase))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            var detalleInvalido = await ConstruirDetalleVmAsync(pedido, vm);
            return View(nameof(Detalle), detalleInvalido);
        }

        try
        {
            await pedidos.AgregarLineaAsync(
                vm.PedidoId,
                User.Identity!.Name!,
                vm.ProductoId,
                vm.Cantidad);

            TempData["MensajeExito"] = "Producto agregado al pedido.";
            return RedirectToAction(nameof(Detalle), new { id = vm.PedidoId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var detalleError = await ConstruirDetalleVmAsync(pedido, vm);
            return View(nameof(Detalle), detalleError);
        }
    }

    private async Task<DetallePedidoVm> ConstruirDetalleVmAsync(Pedido pedido, AgregarLineaVm nuevaLinea)
    {
        if (pedido.Estado == EstadoPedido.Pendiente)
        {
            await CargarProductosActivosAsync(nuevaLinea.ProductoId);
        }

        return new DetallePedidoVm
        {
            PedidoId = pedido.Id,
            Carne = pedido.Carne,
            Fecha = pedido.Fecha,
            Estado = pedido.Estado.ToString(),
            PuedeRecoger = pedido.Estado == EstadoPedido.Listo,
            PuedeAgregarLineas = pedido.Estado == EstadoPedido.Pendiente,
            Total = pedido.Total(),
            Lineas = pedido.Lineas
                .Select(l => new DetalleLineaVm
                {
                    ProductoNombre = l.Producto?.Nombre ?? $"Producto #{l.ProductoId}",
                    Cantidad = l.Cantidad,
                    PrecioUnitario = l.PrecioUnitario,
                    Subtotal = l.Subtotal()
                })
                .ToList(),
            NuevaLinea = nuevaLinea
        };
    }

    private async Task CargarProductosActivosAsync(int? seleccionado = null)
    {
        var productos = await menu.ActivosAsync();
        var items = productos.Select(p => new
        {
            p.Id,
            Texto = $"{p.Nombre} — {p.Precio:C}"
        });

        ViewBag.Productos = new SelectList(items, "Id", "Texto", seleccionado);
    }
}
