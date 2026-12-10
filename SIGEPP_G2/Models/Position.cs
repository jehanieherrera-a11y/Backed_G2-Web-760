using Google.Cloud.Firestore;
using SIGEPP_G2.Constants;

namespace SIGEPP_G2.Models;

[FirestoreData]
public class Position
{
  [FirestoreDocumentId] public string Id { get; set; } = string.Empty;
  [FirestoreProperty] public string CompanyId { get; set; } = string.Empty;
  [FirestoreProperty] public string CompanyName { get; set; } = string.Empty;

  [FirestoreProperty] public string Title { get; set; } = string.Empty;
  [FirestoreProperty] public string Career { get; set; } = string.Empty; 
  [FirestoreProperty] public string Modality { get; set; } = AppConstants.Modality.OnSite;
  [FirestoreProperty] public string Location { get; set; } = string.Empty;
  [FirestoreProperty] public string Schedule { get; set; } = string.Empty;
  [FirestoreProperty] public int DurationWeeks { get; set; }
  [FirestoreProperty] public string Functions { get; set; } = string.Empty; 

  [FirestoreProperty] public int TotalSlots { get; set; }
  [FirestoreProperty] public int FilledSlots { get; set; } = 0;
  [FirestoreProperty] public string Status { get; set; } = AppConstants.PositionStatus.InReview;
  [FirestoreProperty] public List<StatusChange> StatusHistory { get; set; } = new();

  [FirestoreProperty] public int ApplicationsCount { get; set; } = 0;

  [FirestoreProperty] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  [FirestoreProperty] public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
  [FirestoreProperty] public DateTime? PublishedAt { get; set; }
  [FirestoreProperty] public DateTime? ClosedAt { get; set; }

  public int AvailableSlots => TotalSlots - FilledSlots;
}
