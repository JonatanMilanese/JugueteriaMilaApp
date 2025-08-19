using System.ComponentModel.DataAnnotations;

namespace JugueteriaMilaApp.Models;

public class Juguete
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Categoria { get; set; } = string.Empty;

    [Range(0, 1_000_000)]
    [Display(Name = "Precio (ARS)")]
    public decimal Precio { get; set; }

    [Range(0, 10_000)]
    public int Stock { get; set; }

    [Required, StringLength(120)]
    [Display(Name = "Ruta de imagen")]
    public string Imagen { get; set; } = "images/juguetes/default.png";

    [StringLength(200)]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = string.Empty;
}
