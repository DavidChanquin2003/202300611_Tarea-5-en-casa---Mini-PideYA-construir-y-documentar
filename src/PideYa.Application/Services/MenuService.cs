using PideYa.Application.Interfaces;
using PideYa.Domain;

namespace PideYa.Application.Services;

public class MenuService(IProductoRepository productos) : IMenuService
{
    public Task<List<Producto>> ActivosAsync() => productos.ActivosAsync();

    public Task<Producto?> BuscarAsync(int id) => productos.BuscarAsync(id);
}
