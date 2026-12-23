using PideYa.Domain;

namespace PideYa.Application.Interfaces;

public interface IPedidoRepository
{
    Task<Pedido?> BuscarAsync(int id);
    Task<List<Pedido>> DelDiaPorCarneAsync(string carne, DateTime fecha);
    Task AgregarAsync(Pedido pedido);
    Task GuardarAsync(Pedido pedido);
}
