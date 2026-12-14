using System.ComponentModel.DataAnnotations;
using Google.Protobuf.WellKnownTypes;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.DTOs.Positions;

public class SavePositionRequest
{
    [Required(ErrorMessage = "El puesto es  obligatorio.")]
    [StringLength(120, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "La carrera requerida es obligatoria.")]
    [StringLength(120)]
    public string Career { get; set; } = string.Empty;
    
    [Range(1, 100, ErrorMessage = "Los cupos deben estar entre 1 y 100.")]
    public int TotalSlots {get; set;}
    
    [Required(ErrorMessage = "La modalidad es obligatoria.")]
    public string Modality { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "La ubicación es obligacion (en remota puede indicar 'Remoto').")]
    [StringLength(150)]
    public string Location { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "El horario es obligatorio.")]
    [StringLength(100)]
    public string Schedule { get; set; } = string.Empty;
    
    [Range(1, 104, ErrorMessage = "La duración debe estar entre 1 y 104 semanas.")]
    public int DurationWeeks { get; set; }
    
    [Required(ErrorMessage = "Las funciones son obligatorios.")]
    [StringLength(2000,  MinimumLength = 10)]
    public string Functions { get; set; } = string.Empty;
}

public class RejectPositionRequest
{
    [Required(ErrorMessage = "Debes indicar el motivo del rechazo.")]
    [StringLength(500, MinimumLength = 5)]
    public string Reason { get; set; } = string.Empty;
}

public class PositionActionRequest
{
    [StringLength(500)]
    public string? Comment { get; set;}
}

public class StatusChangeDto
{
    public string Status { get; set; } = string.Empty;
    public string ChangeBy { get; set; } = string.Empty;
    public DateTime ChangeAt { get; set; }
    public string? Comment { get; set; }

    public static StatusChangeDto From(StatusChange s) => new()
    {
        Status = s.Status,
        ChangeBy = s.ChangedBy,
        ChangeAt = s.ChangedAt,
        Comment = s.Comment
    };
}


public class PositionDto
{   
    public string Id { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Career { get; set; } = string.Empty;
    public string Modality { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Schedule { get; set; } = string.Empty;
    public int DurationWeeks { get; set; }
    public string Functions { get; set; } = string.Empty;
    
    public int TotalSlots { get; set; }
    public int FilledSlots { get; set; }
    public int AvailableSlots { get; set; }

    public string Status { get; set; } = string.Empty;
    public int ApplicationsCount { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    
    public List<StatusChangeDto> StatusHistory { get; set; } = new();
    
    public static PositionDto From(Position p) => new()
    {
        Id = p.Id,
        CompanyId = p.CompanyId,
        CompanyName = p.CompanyName,
        Title = p.Title,
        Career = p.Career,
        Modality = p.Modality,
        Location = p.Location,
        Schedule = p.Schedule,
        DurationWeeks = p.DurationWeeks,
        Functions = p.Functions,
        TotalSlots = p.TotalSlots,
        FilledSlots = p.FilledSlots,
        AvailableSlots = p.AvailableSlots,
        Status = p.Status,
        ApplicationsCount = p.ApplicationsCount,
        CreatedAt = p.CreatedAt,
        UpdatedAt = p.UpdatedAt,
        PublishedAt = p.PublishedAt,
        ClosedAt = p.ClosedAt,
        StatusHistory = p.StatusHistory.Select(StatusChangeDto.From).ToList()
    };
}

