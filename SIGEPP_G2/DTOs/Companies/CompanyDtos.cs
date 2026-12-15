using System.ComponentModel.DataAnnotations;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.DTOs.Companies;

public class UpdateCompanyRequest
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(120, MinimumLength = 3)]
    public string ContactName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string City { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }
}

public class RejectCompanyRequest
{
    [Required(ErrorMessage = "Debes indicar el motivo del rechazo.")]
    [StringLength(500, MinimumLength = 5)]
    public string Reason { get; set; } = string.Empty;
}

public class CompanyDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string ApprovalStatus { get; set; } = string.Empty;
    public string? RejectionReason { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public static CompanyDto From(Company c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        ContactName = c.ContactName,
        Email = c.Email,
        Phone = c.Phone,
        Address = c.Address,
        City = c.City,
        Description = c.Description,
        ApprovalStatus = c.ApprovalStatus,
        RejectionReason = c.RejectionReason,
        ApprovedAt = c.ApprovedAt,
        IsActive = c.IsActive,
        CreatedAt = c.CreatedAt
    };
}
