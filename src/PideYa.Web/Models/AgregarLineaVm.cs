using System.ComponentModel.DataAnnotations;

namespace PideYa.Web.Models;

public class AgregarLineaVm
{
    [Required]
    public int PedidoId { get; set; }

    [Display(Name = "Producto")]
    [Required(ErrorMessage = "Debes seleccionar un producto.")]
    [Range(1, int.MaxValue, ErrorMessage = "Debes seleccionar un producto válido.")]
    public int ProductoId { get; set; }

    [Display(Name = "Cantidad")]
    [Range(1, 10, ErrorMessage = "Entre 1 y 10 unidades")]
    public int Cantidad { get; set; } = 1;
}
