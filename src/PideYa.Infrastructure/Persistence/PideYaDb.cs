using Microsoft.EntityFrameworkCore;
using PideYa.Domain;

namespace PideYa.Infrastructure.Persistence;

public class PideYaDb(DbContextOptions<PideYaDb> o) : DbContext(o)
{
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<LineaPedido> LineasPedido => Set<LineaPedido>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Producto>(e =>
        {
            e.ToTable("Productos");
            e.Property(p => p.Nombre).HasMaxLength(100).IsRequired();
            e.Property(p => p.Precio).HasPrecision(10, 2);
        });

        b.Entity<Pedido>(e =>
        {
            e.ToTable("Pedidos");
            e.Property(p => p.Carne).HasMaxLength(12).IsRequired();
            e.Property(p => p.Estado).HasConversion<string>().HasMaxLength(20);
            e.HasMany(p => p.Lineas)
                .WithOne()
                .HasForeignKey(l => l.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<LineaPedido>(e =>
        {
            e.ToTable("LineasPedido");
            e.Property(l => l.PrecioUnitario).HasPrecision(10, 2);
            e.HasOne(l => l.Producto)
                .WithMany()
                .HasForeignKey(l => l.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
