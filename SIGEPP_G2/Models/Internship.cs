using Google.Cloud.Firestore;
using SIGEPP_G2.Constants;

namespace SIGEPP_G2.Models;

[FirestoreData]
public class Internship
{
  [FirestoreDocumentId] public string Id { get; set; } = string.Empty;
  [FirestoreProperty] public string StudentId { get; set; } = string.Empty;
  [FirestoreProperty] public string StudentName { get; set; } = string.Empty;
  [FirestoreProperty] public string Career { get; set; } = string.Empty;
  [FirestoreProperty] public string PositionId { get; set; } = string.Empty;
  [FirestoreProperty] public string PositionTitle { get; set; } = string.Empty;
  [FirestoreProperty] public string CompanyId { get; set; } = string.Empty;
  [FirestoreProperty] public string CompanyName { get; set; } = string.Empty;
  [FirestoreProperty] public string ApplicationId { get; set; } = string.Empty;

  [FirestoreProperty] public int RequiredHours { get; set; }
  [FirestoreProperty] public double RegisteredHours { get; set; } = 0;
  [FirestoreProperty] public double ValidatedHours { get; set; } = 0;
  [FirestoreProperty] public double PendingHours { get; set; } = 0;

  [FirestoreProperty] public string Status { get; set; } = AppConstants.InternshipStatus.InProgress;
  [FirestoreProperty] public List<StatusChange> StatusHistory { get; set; } = new();
  [FirestoreProperty] public FinalEvaluation? FinalEvaluation { get; set; }

  [FirestoreProperty] public string? CertificateUrl { get; set; }
  [FirestoreProperty] public string? CertificatePath { get; set; }

  [FirestoreProperty] public DateTime StartDate { get; set; } = DateTime.UtcNow;
  [FirestoreProperty] public DateTime? EndDate { get; set; }
  [FirestoreProperty] public string? ClosedBy { get; set; }

  [FirestoreProperty] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  [FirestoreProperty] public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
  
  
  
