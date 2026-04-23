using System.ComponentModel.DataAnnotations;

namespace cars_dotnet_frontend.Models.Cars;

public class CarViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La marca es obligatoria")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "La marca debe tener entre 3 y 100 caracteres")]
    public string Marca { get; set; }

    [Required(ErrorMessage = "El modelo es obligatorio")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El modelo debe tener entre 3 y 100 caracteres")]
    public string Modelo { get; set; }

    [Range(1886, 2500, ErrorMessage = "Año de fabricación inválido")]
    public int Anio { get; set; }

    [Required(ErrorMessage = "El tipo es obligatorio")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "El tipo debe tener entre 3 y 50 caracteres")]
    public string Tipo { get; set; }

    [Range(1, 100, ErrorMessage = "La cantidad de asientos debe ser mayor a 0")]
    public int CantidadAsientos { get; set; }

    [Required(ErrorMessage = "El color es obligatorio")]
    public string Color { get; set; }

    [Range(0, 1000000, ErrorMessage = "El precio debe ser mayor o igual a 0")]
    public decimal? Precio { get; set; }
}