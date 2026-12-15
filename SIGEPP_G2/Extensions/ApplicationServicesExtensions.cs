using SIGEPP_G2.Services;

namespace SIGEPP_G2.Extensions;

public static class ApplicationServicesExtensions
{
  public static IServiceCollection AddAplicationServices(this IServiceCollection services)
  {
    services.AddHttpClient<FirebaseAuthRestClient>();
    services.AddSingleton<ITokenService, ITokenService>();
    services.AddScoped<IAuthService, AuthService>();


    services.AddScoped<ICareerService, CareerService>();
    services.AddScoped<ICompanyService, CompanyService>();
    services.AddScoped<IStudentService, StudentService>();

    services.AddScoped<IPositionService, PositionService>();
    
    return services;
  }
}
