using Google.Cloud.Firestore;
using SIGEPP_G2.Constants;

namespace SIGEPP_G2.Models;
[FirestoreData]
public class AppUser
{
    [FirestoreDocumentId] public string Id { get; set; } = string.Empty;
    [FirestoreProperty] public string Email { get; set; } = string.Empty;
    [FirestoreProperty] public string FullName { get; set; } = string.Empty;
    [FirestoreProperty] public string Role { get; set; } = string.Empty;
    
    [FirestoreProperty] public string? Career { get; set; }
    [FirestoreProperty] public string? AccountNumber { get; set; }
    [FirestoreProperty] public  bool IsEnabledForInternship { get; set; } = false;
    [FirestoreProperty] public string? Phone { get; set; }
    [FirestoreProperty] public string? CompanyId { get; set; }
    [FirestoreProperty] public bool IsActive { get; set; } = true;
    
    [FirestoreProperty] public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [FirestoreProperty] public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}