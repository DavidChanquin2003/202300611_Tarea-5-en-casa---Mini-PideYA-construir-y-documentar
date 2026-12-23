using Microsoft.EntityFrameworkCore;
using PideYa.Application.Interfaces;
using PideYa.Domain;
using PideYa.Infrastructure.Persistence;

namespace PideYa.Infrastructure.Repositories;

public class PedidoRepositoryEf(PideYaDb db) : IPedidoRepository
{
    public Task<Pedido?> BuscarAsync(int id) =>
        db.Pedidos
            .Include(p => p.Lineas)
            .ThenInclude(l => l.Producto)
            .FirstOrDefaultAsync(p => p.Id == id);

    public Task<List<Pedido>> DelDiaPorCarneAsync(string carne, DateTime fecha)
    {
        var inicioDia = fecha.Date;
        var finDia = inicioDia.AddDays(1);

        return db.Pedidos
            .Include(p => p.Lineas)
            .ThenInclude(l => l.Producto)
            .Where(p => p.Carne == carne && p.Fecha >= inicioDia && p.Fecha < finDia)
            .OrderByDescending(p => p.Fecha)
            .ToListAsync();
    }

    public async Task AgregarAsync(Pedido pedido)
    {
        db.Pedidos.Add(pedido);
        await db.SaveChangesAsync();
    }

    public Task GuardarAsync(Pedido pedido) => db.SaveChangesAsync();
}
