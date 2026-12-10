using Google.Cloud.Firestore;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Infrastructure;

public class FirestoreRepository<T> : IFirestoreRepository<T> where T : class, new()
{
    public CollectionReference Collection { get; }

    public FirestoreRepository(FirebaseService firebase)
    {
        Collection = firebase.GetCollection(CollectionNames.For<T>());
    }
  
    public DocumentReference DocumentRef(string id) => Collection.Document(id);

     public async Task<T?> GetByIdAsync(string id)
    {
        var snapshot = await Collection.Document(id).GetSnapshotAsync();
        return snapshot.Exists ? snapshot.ConvertTo<T>() : null;
    }

    public async Task<List<T>> GetAllAsync()
    {
        var snapshot = await Collection.GetSnapshotAsync();
        return snapshot.Documents.Select(d => d.ConvertTo<T>()).ToList();
    }

    public async Task<List<T>> QueryAsync(Func<CollectionReference, Query> build)
    {
        var snapshot = await build(Collection).GetSnapshotAsync();
        return snapshot.Documents.Select(d => d.ConvertTo<T>()).ToList();
    }
    
    public async Task<string> AddAsync(T entity)
    {
        var reference = await Collection.AddAsync(entity);
        return reference.Id;
    }

    public Task SetAsync(string id, T entity) => Collection.Document(id).SetAsync(entity);

    public Task UpdateAsync(string id, IDictionary<string, object> fields) =>
        Collection.Document(id).UpdateAsync(fields);
  
    public Task DeleteAsync(string id) => Collection.Document(id).DeleteAsync();
}

  
