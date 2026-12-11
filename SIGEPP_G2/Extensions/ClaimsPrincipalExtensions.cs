using System.Security.Claims;
using SIGEPP_G2.Infrastructure;

namespace SIGEPP_G2.Extensions;

public static class AppClaims
{
    public const string UserId = "sub";
    public const string Email = "email";
    public const string Role = "role";
    public const string CompanyId = "companyid";
}

public static class ClaimsPrincipalExtensions
{
    public static string GetuserId(this ClaimsPrincipal user) => 
        user.FindFirstValue(AppClaims.UserId)
        ?? throw AppException.Unauthorized("Token inválido: No contiene el usuario.");
    
    public static string GetRole(this ClaimsPrincipal user) =>
        user.FindFirstValue(AppClaims.Role)
        ?? throw AppException.Unauthorized("Token inválido: No contiene el rol.");
    
    public static string? GetCompanyId(this ClaimsPrincipal user) =>
        user.FindFirstValue(AppClaims.CompanyId);
}