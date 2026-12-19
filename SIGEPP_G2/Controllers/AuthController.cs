using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.DTOs.Auth;
using SIGEPP_G2.Extensions;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]

    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var result = await authService.RegisterStudentAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }
    
    [HttpPost("register-company")]
    [AllowAnonymous]

    public async Task<IActionResult> RegisterCompany(RegisterCompanyRequest request)
    {
        var result = await authService.RegisterCompanyAsync(request);
        return StatusCode(StatusCodes.Status201Created, result);
    }
    
    [HttpPost("login")]
    [AllowAnonymous]
    
    public async Task<IActionResult> Login(LoginRequest request) =>
        Ok(await authService.LoginAsync(request));

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
    {
        await authService.ForgotPasswordAsync(request.Email);
        return Ok(new {message = "Si el correo esta registrado, recibiras un enlace para restablecer su contraseña"});
    }

    [HttpPost("refresh")]
    [Authorize]
    public async Task<ActionResult<AuthResponse>> Refresh() => 
        Ok(await authService.RefreshAsync(User.GetUserId()));

    [HttpPost("me")]
    [Authorize]
    public async Task<ActionResult<UserDto>> Me() =>
        Ok(await authService.GetCurrentUserAsync(User.GetUserId()));

    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout() => NoContent();
}
