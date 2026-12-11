using System.Text;
using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Services;
using SIGEPP_G2.Settings;

namespace SIGEPP_G2.Extensions;

public static class ServiceCollectionExtensions
{
    public const string CorsPolicyName = "SigeppCors";
    
    public static IServiceCollection AddFirebase(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<FirebaseSettings>(config.GetSection(FirebaseSettings.SectionName));
        services.AddSingleton<FirebaseService>();

        var settings = config.GetSection(FirebaseSettings.SectionName).Get<FirebaseSettings>()
                       ?? new FirebaseSettings();
        
        var app = FirebaseApp.DefaultInstance ?? FirebaseApp.Create(new AppOptions
        {
            Credential = GoogleCredential.FromFile(settings.GetFullCredentialsPath()),
            ProjectId = settings.ProjectId
        });
        
        services.AddSingleton(FirebaseAuth.GetAuth(app));
        return services;
    }
    
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IFirestoreRepository<>), typeof(FirestoreRepository<>));
        return services;
    }
    
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<JwtSettings>(config.GetSection(JwtSettings.SectionName));

        var jwt = config.GetSection(JwtSettings.SectionName).Get<JwtSettings>() ?? new JwtSettings();
        if (string.IsNullOrWhiteSpace(jwt.SecretKey) || jwt.SecretKey.Length < 32)
            throw new InvalidOperationException(
                "Jwt:SecretKey no está configurada o tiene menos de 32 caracteres. " +
                "Configúrala con: dotnet user-secrets set \"Jwt:SecretKey\" \"<clave-larga>\"");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false; // conservamos "sub", "role", etc. tal cual
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = AppClaims.UserId,
                    RoleClaimType = AppClaims.Role
                };
            });
        services.AddAuthorization();
        return services;
    }
    
    public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration config)
    {
        var origins = config.GetSection("Cors:AllowedOrigins").Get<string[]>()
                      ?? new[] { "http://localhost:4200" };

        services.AddCors(options =>
            options.AddPolicy(CorsPolicyName, policy =>
                policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

        return services;
    }
                    
                    
}