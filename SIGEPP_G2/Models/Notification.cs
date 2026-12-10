using Google.Cloud.Firestore;

namespace SIGEPP_G2.Models;

[FirestoreData]
public class Notification
{
  [FirestoreDocumentId] public string Id { get; set; } = string.Empty;
  [FirestoreProperty] public string UserId { get; set; } = string.Empty;
  [FirestoreProperty] public string Type { get; set; } = string.Empty;
  [FirestoreProperty] public string Title { get; set; } = string.Empty;
  [FirestoreProperty] public string Message { get; set; } = string.Empty;
  [FirestoreProperty] public string? RelatedId { get; set; }
  [FirestoreProperty] public bool IsRead { get; set; } = false;
  [FirestoreProperty] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
  
