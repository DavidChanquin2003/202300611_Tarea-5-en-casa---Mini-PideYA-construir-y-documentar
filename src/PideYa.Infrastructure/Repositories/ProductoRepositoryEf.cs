using Microsoft.EntityFrameworkCore;
using PideYa.Application.Interfaces;
using PideYa.Domain;
using PideYa.Infrastructure.Persistence;

namespace PideYa.Infrastructure.Repositories;

public class ProductoRepositoryEf(PideYaDb db) : IProductoRepository
{
    public Task<List<Producto>> ActivosAsync() =>
        db.Productos
            .Where(p => p.Activo)
            .OrderBy(p => p.Nombre)
            .ToListAsync();

    public Task<Producto?> BuscarAsync(int id) =>
        db.Productos.FirstOrDefaultAsync(p => p.Id == id);
}
