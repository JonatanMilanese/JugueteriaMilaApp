using System.ComponentModel.DataAnnotations;

namespace JugueteriaMilaApp.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required, StringLength(20, MinimumLength = 3)]
    [Display(Name = "Usuario (login)")]
    public string UsuarioNombre { get; set; } = string.Empty;

    [Required, StringLength(20, MinimumLength = 3)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;

    [Required, StringLength(60, MinimumLength = 3)]
    [Display(Name = "Nombre completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required, RegularExpression("Administrador|General")]
    public string Rol { get; set; } = "General"; // "Administrador" | "General"

    [Required, StringLength(120)]
    [Display(Name = "Ruta de imagen")]
    public string Imagen { get; set; } = "images/usuarios/user.png";
}
