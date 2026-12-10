namespace SIGEPP_G2.Settings;

public class JwtSettings
{
    public const string SectionName = "Jwt";
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = "SIGEPP";
    public string Audience { get; set; } = "SIGEPP-Client";
    public int ExpirationMinutes { get; set; } = 60;
    
}