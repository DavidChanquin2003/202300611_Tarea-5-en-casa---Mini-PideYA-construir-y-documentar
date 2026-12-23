using Microsoft.AspNetCore.Mvc;
using PideYa.Application.Interfaces;
using PideYa.Web.Models;

namespace PideYa.Web.Controllers;

public class MenuController(IMenuService menu) : Controller
{
    // GET /Menu
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var productos = await menu.ActivosAsync();
        var vm = productos
            .Select(p => new ProductoItemVm
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = p.Precio
            })
            .ToList();

        return View(vm);
    }

    // GET /Menu/Detalle/5
    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        var producto = await menu.BuscarAsync(id);
        if (producto is null || !producto.Activo)
        {
            return NotFound();
        }

        var vm = new ProductoItemVm
        {
            Id = producto.Id,
            Nombre = producto.Nombre,
            Precio = producto.Precio
        };

        return View(vm);
    }
}
