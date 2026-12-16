namespace SIGEPP_G2.Services;

public interface IStorageService
{
    Task UploadAsync(string objectName, Stream content, string contentType);
    string GetSignedUrl(string objectName, TimeSpan duration);
    Task DeleteQuietlyAsync(string objectName);
    
}