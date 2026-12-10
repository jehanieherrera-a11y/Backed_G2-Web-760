using Google.Cloud.Firestore;
using SIGEPP_G2.Constants;

namespace SIGEPP_G2.Models;

[FirestoreData]

public class Company
{
  [FirestoreDocumentId] public string Id { get; set; } = string.Empty;
  [FirestoreProperty] public string Name { get; set; } = string.Empty;
  [FirestoreProperty] public string ContactName { get; set; } = string.Empty;
  [FirestoreProperty] public string Email { get; set; } = string.Empty;
  [FirestoreProperty] public string Phone { get; set; } = string.Empty;
  [FirestoreProperty] public string Address { get; set; } = string.Empty;
  [FirestoreProperty] public string City { get; set; } = string.Empty;
  [FirestoreProperty] public string? Description { get; set; }
  [FirestoreProperty] public string OwnerUserId { get; set; } = string.Empty; 
  [FirestoreProperty] public string ApprovalStatus { get; set; } = AppConstants.CompanyStatus.Pending;
  
  [FirestoreProperty] public string? ApprovedBy { get; set; }
  [FirestoreProperty] public DateTime? ApprovedAt { get; set; }
  [FirestoreProperty] public string? RejectionReason { get; set; }
  [FirestoreProperty] public bool IsActive { get; set; } = true;
  [FirestoreProperty] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  [FirestoreProperty] public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
  
