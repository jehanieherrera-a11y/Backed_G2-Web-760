using Google.Apis.Auth.OAuth2;
using Google.Cloud.Storage.V1;
using Microsoft.Extensions.Options;
using SIGEPP_G2.Settings;

namespace SIGEPP_G2.Services;

public class StorageService : IStorageService
{
    private readonly StorageClient _client;
    private readonly UrlSigner _signer;
    private readonly string _bucket;
    private readonly ILogger<StorageService> _logger;

    public StorageService(IOptions<FirebaseSettings> options, ILogger<StorageService> logger)
    {
        _logger = logger;
        var settings = options.Value;

        if (string.IsNullOrWhiteSpace(settings.StorageBucket))
            throw new InvalidOperationException(
                "Falta Firebase:StorageBucket (por ejemplo 'tu-proyecto.firebasestorage.app'). " +
                "Cópialo desde Firebase Console > Storage.");

        _bucket = settings.StorageBucket;

        var credential = GoogleCredential.FromFile(settings.GetFullCredentialsPath());
        _client = StorageClient.Create(credential);
        _signer = UrlSigner.FromCredential(credential);
    }

    public async Task UploadAsync(string objectName, Stream content, string contentType) =>
        await _client.UploadObjectAsync(_bucket, objectName, contentType, content);

    public string GetSignedUrl(string objectName, TimeSpan duration) =>
        _signer.Sign(_bucket, objectName, duration, HttpMethod.Get);

    public async Task DeleteQuietlyAsync(string objectName)
    {
        try
        {
            await _client.DeleteObjectAsync(_bucket, objectName);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo borrar el archivo {Object}", objectName);
        }
    }
}