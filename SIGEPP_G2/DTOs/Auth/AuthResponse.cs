namespace SIGEPP_G2.DTOs.Auth;

public class AuthResponse
{  
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserDto User { get; set; } = new();
}

public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public string fullname { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool  IsActive { get; set; } = true;
    
    public string? career { get; set; }
    public string? AccountNumber { get; set; }
    public bool IsEnabledForInternship { get; set; }

    public string? CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public string? CompanyApprovalStatus { get; set; }
}