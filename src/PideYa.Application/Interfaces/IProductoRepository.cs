using PideYa.Domain;

namespace PideYa.Application.Interfaces;

public interface IProductoRepository
{
    Task<List<Producto>> ActivosAsync();
    Task<Producto?> BuscarAsync(int id);
}
