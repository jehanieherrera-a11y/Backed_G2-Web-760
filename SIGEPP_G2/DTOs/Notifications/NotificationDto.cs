using SIGEPP_G2.Models;

namespace SIGEPP_G2.DTOs.Notifications;

public class NotificationDto
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? RelatedId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public static NotificationDto From(Notification n) => new ()
    {
        Id = n.Id,
        Type = n.Type,
        Title = n.Title,
        Message = n.Message,
        RelatedId = n.RelatedId,
        IsRead = n.IsRead,
        CreatedAt = n.CreatedAt
    };
    
}