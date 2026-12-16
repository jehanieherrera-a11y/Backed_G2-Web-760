using Google.Cloud.Firestore;
using SIGEPP_G2.Constants;

namespace SIGEPP_G2.Models;

[FirestoreData]
public class JobApplication
{
  [FirestoreDocumentId] public string Id { get; set; } = string.Empty;
  [FirestoreProperty] public string StudentId { get; set; } = string.Empty;
  [FirestoreProperty] public string StudentName { get; set; } = string.Empty;
  [FirestoreProperty] public string Career { get; set; } = string.Empty;
  [FirestoreProperty] public string PositionId { get; set; } = string.Empty;
  [FirestoreProperty] public string PositionTitle { get; set; } = string.Empty;
  [FirestoreProperty] public string CompanyId { get; set; } = string.Empty;
  [FirestoreProperty] public string CompanyName { get; set; } = string.Empty;
  [FirestoreProperty] public string Status { get; set; } = AppConstants.ApplicationStatus.Sent;
  [FirestoreProperty] public List<StatusChange> StatusHistory { get; set; } = new();

  [FirestoreProperty] public string ResumeUrl { get; set; } = string.Empty;
  [FirestoreProperty] public string ResumePath { get; set; } = string.Empty;
  [FirestoreProperty] public string CoverLetterUrl { get; set; } = string.Empty;
  [FirestoreProperty] public string CoverLetterPath { get; set; } = string.Empty;

  [FirestoreProperty] public bool OfferSent { get; set; } = false;
  [FirestoreProperty] public DateTime? OfferSentAt { get; set; }

  [FirestoreProperty] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  [FirestoreProperty] public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
