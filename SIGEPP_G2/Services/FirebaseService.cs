using Google.Cloud.Firestore;
using Microsoft.Extensions.Options;
using SIGEPP_G2.Settings;

namespace SIGEPP_G2.Services;

public class FirebaseService
{
    public FirestoreDb Db { get; }

    public FirebaseService(IOptions<FirebaseSettings> options)
    {
        var settings = options.Value;

        if (string.IsNullOrWhiteSpace(settings.ProjectId))
            throw new InvalidOperationException("Falta Firebase:ProjectId en appsettings.json.");

        var credentialsPath = settings.GetFullCredentialsPath();
        if (!File.Exists(credentialsPath))
            throw new FileNotFoundException(
                $"No se encontró el archivo de credenciales de Firebase en '{credentialsPath}'.");

        Db = new FirestoreDbBuilder
        {
            ProjectId = settings.ProjectId,
            CredentialsPath = credentialsPath
        }.Build();
    }
    
    public CollectionReference GetCollection(string collectionName) => Db.Collection(collectionName);
}
