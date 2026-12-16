using System.ComponentModel.DataAnnotations;
using SIGEPP_G2.DTOs.Positions;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.DTOs.Applications;

public class ApplyRequest
{
    [Required(ErrorMessage = "La plaza es obligatoria.")]
    public string PositionId { get; set; } = string.Empty;

    [Required(ErrorMessage = "El currículum es obligatorio.")]
    public IFormFile Resume { get; set; } = default!;

    [Required(ErrorMessage = "La carta de presentación es obligatoria.")]
    public IFormFile CoverLetter { get; set; } = default!;
}

public class UpdateApplicationStatusRequest
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    public string Status { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Comment { get; set; }
}

public class StudentProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Career { get; set; }
    public string? AccountNumber { get; set; }
    public string? Phone { get; set; }

    public static StudentProfileDto From(AppUser u) => new()
    {
        Id = u.Id,
        FullName = u.FullName,
        Email = u.Email,
        Career = u.Career,
        AccountNumber = u.AccountNumber,
        Phone = u.Phone
    };
}

public class ApplicationDto
{
    public string Id { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string Career { get; set; } = string.Empty;
    public string PositionId { get; set; } = string.Empty;
    public string PositionTitle { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;
    public bool OfferSent { get; set; }
    public DateTime? OfferSentAt { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<StatusChangeDto> StatusHistory { get; set; } = new();
    
    public string? ResumeUrl { get; set; }
    public string? CoverLetterUrl { get; set; }
    
    public StudentProfileDto? Student { get; set; }

    public static ApplicationDto From(
        JobApplication a, string? resumeUrl = null, string? coverLetterUrl = null, StudentProfileDto? student = null) => new()
    {
        Id = a.Id,
        StudentId = a.StudentId,
        StudentName = a.StudentName,
        Career = a.Career,
        PositionId = a.PositionId,
        PositionTitle = a.PositionTitle,
        CompanyId = a.CompanyId,
        CompanyName = a.CompanyName,
        Status = a.Status,
        OfferSent = a.OfferSent,
        OfferSentAt = a.OfferSentAt,
        CreatedAt = a.CreatedAt,
        UpdatedAt = a.UpdatedAt,
        StatusHistory = a.StatusHistory.Select(StatusChangeDto.From).ToList(),
        ResumeUrl = resumeUrl,
        CoverLetterUrl = coverLetterUrl,
        Student = student
    };
}

public class AcceptOfferResult
{
    public string InternshipId { get; set; } = string.Empty;
    public string ApplicationStatus { get; set; } = string.Empty;
    public bool PositionClosed { get; set; }
    public int CancelledApplications { get; set; }
}