using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using SIGEPP_G2.DTOs.Auth;
using SIGEPP_G2.Extensions;
using SIGEPP_G2.Services;
using LoginRequest = SIGEPP_G2.DTOs.Auth.LoginRequest;
using RegisterRequest = SIGEPP_G2.DTOs.Auth.RegisterRequest;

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
    public async Task<IActionResult<AuthResponse>> Refresh() =>
        Ok(await authService.RefreshAsync(User.GetUserId()));

    [HttpPost("me")]
    [Authorize]
    public async Task<IActionResult<UserDTo>> Me() =>
        Ok(await authService.GetCurrentUserAsync(User.GetUserId()));

    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout() => NoContent();
}
