using Google.Cloud.Firestore;

namespace SIGEPP_G2.Models;

[Firestoredata]
public class Career
{
  [FirestoreDocumentId] public string Id { get; set; } = string.Empty;
  [FirestoreProperty] public string Name { get; set; } = string.Empty;
  [FirestoreProperty] public int RequiredHours { get; set; }
  [FirestoreProperty] public bool IsActive { get; set; } = true;
  [FirestoreProperty] public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
