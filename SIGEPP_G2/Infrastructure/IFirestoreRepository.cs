using Google.Cloud.Firestore;

namespace SIGEPP_G2.Infrastructure;

public interface IFirestoreRepository<T> where T : class, new()
{
  CollectionReference Collection { get; }
  DocumentReference DocumentRef(string id);

  Task<T?> GetByIdAsync(string id);
  Task<List<T>> GetAllAsync();

  Task<List<T>> QueryAsync(Func<CollectionReference, Query> build);

  Task<string> AddAsync(T entity);
  Task SetAsync(string id, T entity);

  Task UpdateAsync(string id, IDictionary<string, object> fields);
  Task DeleteAsync(string id);
}
