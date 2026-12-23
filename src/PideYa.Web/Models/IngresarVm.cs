using System.ComponentModel.DataAnnotations;

namespace PideYa.Web.Models;

public class IngresarVm
{
    [Display(Name = "Carné estudiantil")]
    [Required(ErrorMessage = "Ingresa tu número de carné.")]
    [StringLength(12, MinimumLength = 4, ErrorMessage = "El carné debe tener entre 4 y 12 caracteres.")]
    [RegularExpression(@"^[A-Za-z0-9-]+$", ErrorMessage = "Solo se permiten letras, números o guiones.")]
    public string Carne { get; set; } = "";

    public string? ReturnUrl { get; set; }
}
