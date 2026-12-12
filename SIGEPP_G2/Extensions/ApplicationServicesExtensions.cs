using SIGEPP_G2.Services;

namespace SIGEPP_G2.Extensions;


public static class ApplicationServicesExtensions

{
  public static IServiceCollection AddAplicationServices(this IServiceCollection Services)
  {
    services.AddHttpClient<FirebaseAuthRestClient>();
    services.AddSingleton<ITokenService, ITokenService>();
    services.AddScoped<IAuthService, AuthService>();

    return services;

  }
  
}