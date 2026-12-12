using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Settings;

namespace SIGEPP_G2.Services;

public class FirebaseAuthRestClient(
HttpClient http,
IOptions<FirebaseSettings> options,
ILogger<FirebaseAuthRestClient> logger)
{
    private const string BaseUrl = "https://identitytoolkit.googleapis.com/v1/";
    
    public async Task<string> SignInWithPasswordAsync(string email, string password)
    {
        var (ok, content) = await SendAsync("accounts:signInWithPassword",
            new { email, password, returnSecureToken = true });

        if (!ok) throw MapSignInError(ExtractError(content));

        using var doc = JsonDocument.Parse(content);
        return doc.RootElement.GetProperty("localId").GetString()
               ?? throw new InvalidOperationException("Firebase no devolvió el uid.");
    }
    
    public async Task SendPasswordResetAsync(string email)
    {
        var (ok, content) = await SendAsync("accounts:sendOobCode",
            new { requestType = "PASSWORD_RESET", email });

        if (ok) return;

        var error = ExtractError(content);
        if (error.Contains("EMAIL_NOT_FOUND")) return;

        logger.LogError("Firebase no pudo enviar el correo de recuperación: {Error}", error);
        throw new AppException(502, "No se pudo enviar el correo de recuperación. Intenta más tarde.", "firebase_error");
    }
    
    private async Task<(bool Ok, string Content)> SendAsync(string endpoint, object body)
    {
        var apiKey = options.Value.WebApiKey;
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException(
                "Falta Firebase:WebApiKey. Configúrala con: dotnet user-secrets set \"Firebase:WebApiKey\" \"<clave>\"");

        var url = $"{BaseUrl}{endpoint}?key={Uri.EscapeDataString(apiKey)}";
        using var response = await http.PostAsJsonAsync(url, body);
        var content = await response.Content.ReadAsStringAsync();
        return (response.IsSuccessStatusCode, content);
    }
    
    private static string ExtractError(string content)
    {
        try
        {
            using var doc = JsonDocument.Parse(content);
            return doc.RootElement.GetProperty("error").GetProperty("message").GetString() ?? "UNKNOWN";
        }
        catch
        {
            return "UNKNOWN";
        }
    }
    
    private AppException MapSignInError(string error)
    {
        if (error.Contains("EMAIL_NOT_FOUND") ||
            error.Contains("INVALID_PASSWORD") ||
            error.Contains("INVALID_LOGIN_CREDENTIALS"))
            return AppException.Unauthorized("Correo o contraseña incorrectos.", "invalid_credentials");

        if (error.Contains("USER_DISABLED"))
            return AppException.Forbidden("La cuenta está deshabilitada.", "account_disabled");

        if (error.Contains("TOO_MANY_ATTEMPTS"))
            return new AppException(429, "Demasiados intentos. Intenta de nuevo más tarde.", "too_many_attempts");

        logger.LogError("Error inesperado de Firebase al iniciar sesión: {Error}", error);
        return new AppException(502, "No se pudo comunicar con el servicio de autenticación.", "firebase_error");
    }
}