using Microsoft.EntityFrameworkCore;
using PideYa.Domain;

namespace PideYa.Infrastructure.Persistence;

public static class PideYaSeed
{
    public static async Task InicializarAsync(PideYaDb db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Productos.AnyAsync())
        {
            var productos = new List<Producto>
            {
                new() { Nombre = "Café americano", Precio = 12.00m, Activo = true },
                new() { Nombre = "Sándwich de pollo", Precio = 25.00m, Activo = true },
                new() { Nombre = "Pan con frijol y queso", Precio = 15.00m, Activo = true },
                new() { Nombre = "Jugo de naranja natural", Precio = 14.50m, Activo = true },
                new() { Nombre = "Empanada de carne", Precio = 10.00m, Activo = true },
                new() { Nombre = "Tamal de elote (Agotado)", Precio = 18.00m, Activo = false }
            };

            db.Productos.AddRange(productos);
            await db.SaveChangesAsync();
        }

        if (!await db.Pedidos.AnyAsync())
        {
            var cafe = await db.Productos.FirstAsync(p => p.Nombre == "Café americano");
            var sandwich = await db.Productos.FirstAsync(p => p.Nombre == "Sándwich de pollo");
            var jugo = await db.Productos.FirstAsync(p => p.Nombre == "Jugo de naranja natural");
            var empanada = await db.Productos.FirstAsync(p => p.Nombre == "Empanada de carne");

            var hoy = DateTime.Today;

            var pedidoListo = new Pedido
            {
                Carne = "202300123",
                Fecha = hoy.AddHours(8).AddMinutes(15)
            };
            pedidoListo.AgregarLinea(cafe, 1);
            pedidoListo.AgregarLinea(sandwich, 1);
            pedidoListo.MarcarPagado();
            pedidoListo.MarcarListo();

            var pedidoPagado = new Pedido
            {
                Carne = "202300123",
                Fecha = hoy.AddHours(10).AddMinutes(30)
            };
            pedidoPagado.AgregarLinea(jugo, 2);
            pedidoPagado.MarcarPagado();

            var pedidoPendiente = new Pedido
            {
                Carne = "202300123",
                Fecha = hoy.AddHours(11).AddMinutes(45)
            };
            pedidoPendiente.AgregarLinea(empanada, 2);

            db.Pedidos.AddRange(pedidoListo, pedidoPagado, pedidoPendiente);
            await db.SaveChangesAsync();
        }
    }
}
