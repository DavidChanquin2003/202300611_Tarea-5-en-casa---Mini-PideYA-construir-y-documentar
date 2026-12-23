using PideYa.Domain;

namespace PideYa.Application.Interfaces;

public interface IPedidoService
{
    Task<int> CrearAsync(string carne, int productoId, int cantidad);
    Task AgregarLineaAsync(int pedidoId, string carne, int productoId, int cantidad);
    Task<Pedido?> BuscarAsync(int id);
    Task<List<Pedido>> DelDiaAsync(string carne);
}
