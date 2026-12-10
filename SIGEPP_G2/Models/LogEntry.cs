using Google.Cloud.Firestore;
using SIGEPP_G2.Constants;

namespace SIGEPP_G2.Models;

[FirestoreData]
public class LogEntry
{
  [FirestoreDocumentId] public string Id { get; set; } = string.Empty;
  [FirestoreProperty] public string InternshipId { get; set; } = string.Empty;
  [FirestoreProperty] public string StudentId { get; set; } = string.Empty;
  [FirestoreProperty] public string CompanyId { get; set; } = string.Empty;

  [FirestoreProperty] public DateTime Date { get; set; } 
  [FirestoreProperty] public double Hours { get; set; }
  [FirestoreProperty] public string Description { get; set; } = string.Empty;

  [FirestoreProperty] public string Status { get; set; } = AppConstants.LogEntryStatus.Pending;
  [FirestoreProperty] public string? ReviewComment { get; set; }
  [FirestoreProperty] public string? ReviewedBy { get; set; }
  [FirestoreProperty] public DateTime? ReviewedAt { get; set; }

  [FirestoreProperty] public bool IsLocked { get; set; } = false;
  [FirestoreProperty] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  [FirestoreProperty] public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
