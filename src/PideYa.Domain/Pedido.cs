namespace PideYa.Domain;

public class Pedido
{
    public int Id { get; set; }
    public string Carne { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Now;
    public EstadoPedido Estado { get; private set; } = EstadoPedido.Pendiente;
    public List<LineaPedido> Lineas { get; } = [];

    public decimal Total() => Lineas.Sum(l => l.Subtotal());

    public void AgregarLinea(Producto producto, int cantidad)
    {
        ArgumentNullException.ThrowIfNull(producto);

        if (Estado != EstadoPedido.Pendiente)
        {
            throw new InvalidOperationException("Solo se pueden agregar productos a un pedido pendiente.");
        }

        if (!producto.Activo)
        {
            throw new InvalidOperationException("No se puede pedir un producto inactivo.");
        }

        if (cantidad is < 1 or > 10)
        {
            throw new InvalidOperationException("La cantidad debe estar entre 1 y 10 unidades.");
        }

        var existente = Lineas.FirstOrDefault(l => l.ProductoId == producto.Id);
        if (existente is not null)
        {
            var nuevaCantidad = existente.Cantidad + cantidad;
            if (nuevaCantidad > 10)
            {
                throw new InvalidOperationException("No puedes superar 10 unidades del mismo producto en un pedido.");
            }

            existente.Cantidad = nuevaCantidad;
            return;
        }

        Lineas.Add(new LineaPedido
        {
            ProductoId = producto.Id,
            Producto = producto,
            Cantidad = cantidad,
            PrecioUnitario = producto.Precio
        });
    }

    public void MarcarPagado()
    {
        if (Estado != EstadoPedido.Pendiente)
        {
            throw new InvalidOperationException("Solo un pedido pendiente puede marcarse como pagado.");
        }

        if (Lineas.Count == 0)
        {
            throw new InvalidOperationException("Un pedido sin líneas no puede pagarse.");
        }

        Estado = EstadoPedido.Pagado;
    }

    public void MarcarListo()
    {
        if (Estado != EstadoPedido.Pagado)
        {
            throw new InvalidOperationException("Solo un pedido pagado puede estar listo.");
        }

        Estado = EstadoPedido.Listo;
    }
}
