using SIGEPP_G2.Services;
using SIGEPP_G2.Settings;

namespace SIGEPP_G2.Extensions;

public static class ApplicationServicesExtensions
{
  public static IServiceCollection AddApplicationServices(this IServiceCollection services)
  {
    //modulo autenticacion
    services.AddHttpClient<FirebaseAuthRestClient>();
    services.AddSingleton<ITokenService, ITokenService>();
    services.AddScoped<IAuthService, AuthService>();

    //modulo admin
    services.AddScoped<ICareerService, CareerService>();
    services.AddScoped<ICompanyService, CompanyService>();
    services.AddScoped<IStudentService, StudentService>();

    //modulo plazas
    services.AddScoped<IPositionService, PositionService>();
    
    //modulo postulaciones
    services.AddHttpContextAccessor();
    services.AddOptions<StorageSettings>().BindConfiguration(StorageSettings.SectionName);
    services.AddSingleton<LocalStorageService>();
    services.AddSingleton<IStorageService>(sp => sp.GetRequiredService<LocalStorageService>());
    services.AddScoped<INotificationService, NotificationService>();
    services.AddScoped<IApplicationService, ApplicationService>();
    
    // modulo prácticas
    services.AddSingleton<ICertificateService, CertificateService>();
    services.AddScoped<IInternshipService, InternshipService>();
    services.AddScoped<ILogEntryService, LogEntryService>();
    
    //modulo reportes 
    services.AddMemoryCache();
    services.AddScoped<IReportService, ReportService>();

    
    return services;
  }
}
