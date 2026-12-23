using PideYa.Application.Interfaces;
using PideYa.Domain;

namespace PideYa.Application.Services;

public class PedidoService(
    IPedidoRepository repo,
    IProductoRepository productos)
    : IPedidoService
{
    public async Task<int> CrearAsync(string carne, int productoId, int cantidad)
    {
        if (string.IsNullOrWhiteSpace(carne))
        {
            throw new InvalidOperationException("El carné del estudiante es obligatorio.");
        }

        var producto = await productos.BuscarAsync(productoId)
            ?? throw new InvalidOperationException("El producto seleccionado no existe.");

        var pedido = new Pedido
        {
            Carne = carne.Trim(),
            Fecha = DateTime.Now
        };

        pedido.AgregarLinea(producto, cantidad);
        await repo.AgregarAsync(pedido);
        return pedido.Id;
    }

    public async Task AgregarLineaAsync(int pedidoId, string carne, int productoId, int cantidad)
    {
        var pedido = await repo.BuscarAsync(pedidoId)
            ?? throw new InvalidOperationException("El pedido indicado no existe.");

        if (!string.Equals(pedido.Carne, carne.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("No puedes modificar un pedido que pertenece a otro carné.");
        }

        var producto = await productos.BuscarAsync(productoId)
            ?? throw new InvalidOperationException("El producto seleccionado no existe.");

        pedido.AgregarLinea(producto, cantidad);
        await repo.GuardarAsync(pedido);
    }

    public Task<Pedido?> BuscarAsync(int id) => repo.BuscarAsync(id);

    public Task<List<Pedido>> DelDiaAsync(string carne) =>
        repo.DelDiaPorCarneAsync(carne.Trim(), DateTime.Today);
}
