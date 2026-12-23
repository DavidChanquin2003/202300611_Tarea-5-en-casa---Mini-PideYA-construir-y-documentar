using PideYa.Domain;

namespace PideYa.Application.Interfaces;

public interface IMenuService
{
    Task<List<Producto>> ActivosAsync();
    Task<Producto?> BuscarAsync(int id);
}
