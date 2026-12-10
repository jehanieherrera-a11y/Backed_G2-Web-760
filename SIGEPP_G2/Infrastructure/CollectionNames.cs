using SIGEPP_G2.Constants;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.Infrastructure;

public static class CollectionNames
{
    private static readonly Dictionary<Type, string> Map = new()
    {
        [typeof(AppUser)] = AppConstants.Collections.Users,
        [typeof(Company)] = AppConstants.Collections.Companies,
        [typeof(Position)] = AppConstants.Collections.Positions,
        [typeof(JobApplication)] = AppConstants.Collections.Applications,
        [typeof(Internship)] = AppConstants.Collections.Internships,
        [typeof(LogEntry)] = AppConstants.Collections.LogEntries,
        [typeof(Career)] = AppConstants.Collections.Careers,
        [typeof(Notification)] = AppConstants.Collections.Notifications,
    };
    public static string For<T>() =>
        Map.TryGetValue(typeof(T), out var name)
            ? name
            : throw new InvalidOperationException($"No hay colección registrada para {typeof(T).Name}.");
}
