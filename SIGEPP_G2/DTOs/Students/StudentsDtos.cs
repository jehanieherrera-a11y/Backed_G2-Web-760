using System.ComponentModel.DataAnnotations;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.DTOs.Students;

public class UpdateStudentRequest
{
    [Required, StringLength(120, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string Career { get; set; } = string.Empty;

    [Required, StringLength(20, MinimumLength = 3)]
    public string AccountNumber { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Phone { get; set; }
}

public class SetEnabledRequest
{
    public bool Enabled { get; set; }
    
}

public class StudentDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Career { get; set; }
    public string? AccountNumber { get; set; }
    public string? Phone { get; set; }
    public bool IsEnabledForInternship { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    
public static StudentDto From(AppUser u) => new()
    {
        Id = u.Id,
        Email = u.Email,
        FullName = u.FullName,
        Career = u.Career,
        AccountNumber = u.AccountNumber,
        Phone = u.Phone,
        IsEnabledForInternship = u.IsEnabledForInternship,
        IsActive = u.IsActive,
        CreatedAt = u.CreatedAt
    };
}