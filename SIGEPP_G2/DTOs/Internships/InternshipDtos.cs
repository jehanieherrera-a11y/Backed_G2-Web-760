using System.ComponentModel.DataAnnotations;
using SIGEPP_G2.DTOs.Positions;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.DTOs.Internships;

public class SaveFinalEvaluationRequest
{
    [Range(0, 100, ErrorMessage =  "La nota debe estar entre 0 y 100.")]
    public double Score { get; set; }
    
    [Required(ErrorMessage = "Los comentarios de la evaluacion son obligatorios.")]
    [StringLength(1000, MinimumLength = 10)]
    public string Comments { get; set; } = string.Empty;
}

public class FinalEvaluationDto
{
    public double Score {get; set;}
    public string Comments {get; set;} = string.Empty;
    public string EvaluateBy {get; set;} = string.Empty;
    public DateTime EvaluatedAt {get; set;}

    public static FinalEvaluationDto From(FinalEvaluation e) => new()
    {
        Score = e.Score,
        Comments = e.Comments,
        EvaluateBy = e.EvaluatedBy,
        EvaluatedAt = e.EvaluatedAt
    };
}

public class CertificateDto
{
    public string Url { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class InternshipDto
{
    public string Id { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string Career { get; set; } = string.Empty;
    public string PositionId { get; set; } = string.Empty;
    public string PositionTitle { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string ApplicationId { get; set; } = string.Empty;
    
    public int RequiredHours { get; set; }
    public double RegisteredHours { get; set; }
    public double ValidatedHours { get; set; }
    public double PendingHours { get; set; }
    public double RemainingHours { get; set; }
    public double ProgressPercent { get; set; }
    
    public string Status { get; set; } = string.Empty;
    public List<StatusChangeDto> StatusHistory { get; set; } = new();
    public FinalEvaluationDto? FinalEvaluation { get; set; }
    public bool HasCertificate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public static InternshipDto From(Internship i) => new()
    {
        Id = i.Id,
        StudentId = i.StudentId,
        StudentName = i.StudentName,
        Career = i.Career,
        PositionId = i.PositionId,
        PositionTitle = i.PositionTitle,
        CompanyId = i.CompanyId,
        CompanyName = i.CompanyName,
        ApplicationId = i.ApplicationId,
        RequiredHours = i.RequiredHours,
        RegisteredHours = i.RegisteredHours,
        ValidatedHours = i.ValidatedHours,
        PendingHours = i.PendingHours,
        RemainingHours = Math.Max(0, Math.Round(i.RequiredHours - i.ValidatedHours, 2)),
        ProgressPercent = i.RequiredHours > 0
            ? Math.Min(100, Math.Round(i.ValidatedHours / i.RequiredHours * 100, 1))
            : 0,
        Status = i.Status,
        StatusHistory = i.StatusHistory.Select(StatusChangeDto.From).ToList(),
        FinalEvaluation = i.FinalEvaluation is null ? null : FinalEvaluationDto.From(i.FinalEvaluation),
        HasCertificate = !string.IsNullOrEmpty(i.CertificatePath),
        StartDate = i.StartDate,
        EndDate = i.EndDate
    };
}


