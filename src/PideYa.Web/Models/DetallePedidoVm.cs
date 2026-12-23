namespace PideYa.Web.Models;

public class DetalleLineaVm
{
    public string ProductoNombre { get; init; } = "";
    public int Cantidad { get; init; }
    public decimal PrecioUnitario { get; init; }
    public decimal Subtotal { get; init; }
}

public class DetallePedidoVm
{
    public int PedidoId { get; init; }
    public string Carne { get; init; } = "";
    public DateTime Fecha { get; init; }
    public string Estado { get; init; } = "";
    public bool PuedeRecoger { get; init; }
    public bool PuedeAgregarLineas { get; init; }
    public decimal Total { get; init; }
    public List<DetalleLineaVm> Lineas { get; init; } = [];
    public AgregarLineaVm NuevaLinea { get; init; } = new();
}
