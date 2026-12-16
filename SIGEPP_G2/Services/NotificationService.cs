using Google.Cloud.Firestore;
using SIGEPP_G2.DTOs.Notifications;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Models;

namespace SIGEPP_G2.Services;

public class NotificationService(
    FirebaseService firebase,
    IFirestoreRepository<Notification> notifications) : INotificationService
{
    public void AddTo(WriteBatch batch, string userId, string type, string title, string message, string? relatedId) =>
        batch.Set(notifications.Collection.Document(), Build(userId, type, title, message, relatedId));
    
    public void AddTo(Transaction transaction, string userId, string type, string title, string message, string? relatedId) =>
        transaction.Create(notifications.Collection.Document(), Build(userId, type, title, message, relatedId));
    
    public async Task<List<NotificationDto>> GetMineAsync(string userId, bool unreadOnly)
    {
        var list = await notifications.QueryAsync(c => c.WhereEqualTo("UserId", userId));

        return list
            .Where(n => !unreadOnly || !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .Take(100)
            .Select(NotificationDto.From)
            .ToList();
    }
    
    public async Task<int> CountUnreadAsync(string userId)
    {
        var list = await notifications.QueryAsync(c => c
            .WhereEqualTo("UserId", userId)
            .WhereEqualTo("IsRead", false));
        return list.Count;
    }

    public async Task MarkAsReadAsync(string userId, string id)
    {
        var notification = await notifications.GetByIdAsync(id);
        if (notification is null || notification.UserId != userId)
            throw AppException.NotFound("La notificación no existe.");

        if (notification.IsRead) return;

        await notifications.UpdateAsync(id, new Dictionary<string, object> { ["IsRead"] = true });
    }
    
    public async Task MarkAllAsReadAsync(string userId)
    {
        var unread = await notifications.QueryAsync(c => c
            .WhereEqualTo("UserId", userId)
            .WhereEqualTo("IsRead", false));

        foreach (var chunk in unread.Chunk(400))
        {
            var batch = firebase.Db.StartBatch();
            foreach (var n in chunk)
                batch.Update(notifications.DocumentRef(n.Id), new Dictionary<string, object> { ["IsRead"] = true });
            await batch.CommitAsync();
        }
    }
    
    private static Notification Build(string userId, string type, string title, string message, string? relatedId) => new()
    {
        UserId = userId,
        Type = type,
        Title = title,
        Message = message,
        RelatedId = relatedId,
        IsRead = false,
        CreatedAt = DateTime.UtcNow
    };

}