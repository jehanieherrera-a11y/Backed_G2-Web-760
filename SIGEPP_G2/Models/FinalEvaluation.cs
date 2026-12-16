using Google.Cloud.Firestore;

namespace SIGEPP_G2.Models;

[FirestoreData]
public class FinalEvaluation
{
  [FirestoreProperty] public double Score { get; set; }
  [FirestoreProperty] public string Comments { get; set; } = string.Empty;
  [FirestoreProperty] public string EvaluatedBy { get; set; } = string.Empty;
  [FirestoreProperty] public DateTime EvaluatedAt { get; set; } = DateTime.UtcNow;
  
}
