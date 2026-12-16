using Google.Cloud.Firestore;
using SIGEPP_G2.DTOs.Notifications;

namespace SIGEPP_G2.Services;

public interface INotificationService
{
    void AddTo(WriteBatch batch, string userId, string type, string title, string message, string? relatedId);
    
    void AddTo(Transaction transaction, string userId, string type, string title, string message, string? relatedId);

    Task<List<NotificationDto>> GetMineAsync(string userId, bool unreadOnly);
    Task<int> CountUnreadAsync(string userId);
    Task MarkAsReadAsync(string userId, string id);
    Task MarkAllAsReadAsync(string userId);
}