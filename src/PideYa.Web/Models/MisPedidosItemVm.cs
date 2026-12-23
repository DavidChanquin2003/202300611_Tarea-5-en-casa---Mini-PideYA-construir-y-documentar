namespace PideYa.Web.Models;

public class MisPedidosItemVm
{
    public int PedidoId { get; init; }
    public DateTime Fecha { get; init; }
    public string Estado { get; init; } = "";
    public decimal Total { get; init; }
    public bool PuedeRecoger { get; init; }
    public int CantidadArticulos { get; init; }
}
