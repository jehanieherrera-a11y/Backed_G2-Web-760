using System.ComponentModel.DataAnnotations;
namespace SIGEPP_G2.DTOs.Auth;

public class RegisterRequest
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 6 y 100 caracteres.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(120, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "La carrera es obligatoria.")]
    [StringLength(120)]
    public string Career { get; set; } = string.Empty;

    [Required(ErrorMessage = "El número de cuenta es obligatorio.")]
    [StringLength(20, MinimumLength = 3)]
    public string AccountNumber { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Phone { get; set; } 
}