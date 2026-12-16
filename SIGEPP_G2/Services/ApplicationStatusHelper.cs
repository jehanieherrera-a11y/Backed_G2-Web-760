using SIGEPP_G2.Models;

namespace SIGEPP_G2.Services;

public class ApplicationStatusHelper
{
    public static void Apply(JobApplication application, string status, string changedBy, string? comment)
    {
        var now = DateTime.UtcNow;
        application.Status = status;
        application.UpdatedAt = now;
        application.StatusHistory.Add(new StatusChange
        {
            Status = status,
            ChangedBy = changedBy,
            ChangedAt = now,
            Comment = comment
        });
    }
    
}