using System.ComponentModel.DataAnnotations;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.DTOs.LogEntries;

public class SaveLogEntryRequest
{
    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateTime Date { get; set; }
    
    [Range(0.25, 12, ErrorMessage = "Las horas deben estar entre 0.25 y 12 por registro.")]
    public double Hours { get; set; }
    
    [Required(ErrorMessage = "La descripción de la actividad es obligatoria.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "La descripcion debe tener entre 10 y 1000 caracteres.")]
    public string Description { get; set; } = string.Empty;
}

public class CreateLogEntryRequest : SaveLogEntryRequest
{
    [Required(ErrorMessage = "La práctica es  obligatoria.")]
    public string InternshipId { get; set; } = string.Empty;
}

public class ReviewLogEntryRequest
{
    public bool Approve { get; set; }
    
    [StringLength(500)]
    public string? comment { get; set; }
}

public class LogEntryDto
{
    public string Id { get; set; } = string.Empty;
    public string InternshipId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public double Hours { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? ReviewComment { get; set; }
    public DateTime? ReviewedAt { get; set; }
    
    public bool IsLocked { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public static LogEntryDto From(LogEntry e) => new()
    {
        Id = e.Id,
        InternshipId = e.InternshipId,
        Date = e.Date,
        Hours = e.Hours,
        Description = e.Description,
        Status = e.Status,
        ReviewComment = e.ReviewComment,
        ReviewedAt = e.ReviewedAt,
        IsLocked = e.IsLocked,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt
    };

}