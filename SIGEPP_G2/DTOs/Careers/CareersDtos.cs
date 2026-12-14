using System.ComponentModel.DataAnnotations;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.DTOs.Careers;

public class SaveCareerRequest
{
    [Required(ErrorMessage = "El nombre de la carrera es obligatorio.")]
    [StringLength(120, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 5000, ErrorMessage = "Las horas requeridas deben estar entre 1 y 5000.")]
    public int RequiredHours { get; set; } 
}

public class CareerDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int RequiredHours { get; set; }
    public bool IsActive { get; set; }

    public static CareerDto From(Career c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        RequiredHours = c.RequiredHours,
        IsActive = c.IsActive
    };
}