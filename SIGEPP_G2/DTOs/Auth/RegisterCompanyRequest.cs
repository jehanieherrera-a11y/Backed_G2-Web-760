using System.ComponentModel.DataAnnotations;

namespace SIGEPP_G2.DTOs.Auth;

public class RegisterCompanyRequest
{
    [Required,EmailAddress(ErrorMessage ="El correo no tineeun formato valido")]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 6 y 100 caracteres.")]
    public string Password { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "El nombre del responsable es obligatorio.")]
    [StringLength(120, MinimumLength = 3)]
    public string ContactName { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre de la empresa es obligatorio.")]
    [StringLength(150, MinimumLength = 2)]
    public string CompanyName { get; set; } = string.Empty;
    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ciudad es obligatoria.")]
    [StringLength(80)]
    public string City { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }
}