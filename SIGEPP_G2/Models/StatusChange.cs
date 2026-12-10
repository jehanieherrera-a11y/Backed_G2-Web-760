using Google.Cloud.Firestore;

namespace SIGEPP_G2.Models;

[FirestoreData]
public class StatusChange
{
  [FirestoreProperty] public string Status { get; set; } = string.Empty;
  [FirestoreProperty] public string ChangedBy { get; set; } = string.Empty; // uid
  [FirestoreProperty] public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
  [FirestoreProperty] public string? Comment { get; set; }
}
