using SIGEPP_G2.DTOs.Auth;

namespace SIGEPP_G2.Services;

public interface IAuthService
{   
    Task<AuthResponse> RegisterStudentAsync(RegisterRequest request);
    Task<AuthResponse> RegisterCompanyAsync(RegisterCompanyRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RefreshAsync(string userId);
    Task<UserDto> GetCurrentUserAsync(string userId);
    Task ForgotPasswordAsync(string email);
}