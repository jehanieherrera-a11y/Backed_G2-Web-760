using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using SIGEPP_G2.Settings;

namespace SIGEPP_G2.Services;

public class LocalStorageService : IStorageService
{
    private readonly string _root;
    private readonly byte[] _key;
    private readonly IHttpContextAccessor _http;
    private readonly ILogger<LocalStorageService> _logger;

    public LocalStorageService(
        IOptions<StorageSettings> storage,
        IOptions<JwtSettings> jwt,
        IHostEnvironment env,
        IHttpContextAccessor http,
        ILogger<LocalStorageService> logger)
    {
        _http = http;
        _logger = logger;
        
        var configured = storage.Value.RootPath;
        _root = Path.GetFullPath(
            Path.IsPathRooted(configured) ? configured :  Path.Combine(env.ContentRootPath, configured));
        Directory.CreateDirectory(_root);

        _key = Encoding.UTF8.GetBytes("sigepp-files:" + jwt.Value.SecretKey);
    }
    
    public async Task UploadAsync(string objectName, Stream content, string contentType)
    {
        var fullPath = ResolvePath(objectName);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var file = File.Create(fullPath);
        await content.CopyToAsync(file);
    }
    
    public string GetSignedUrl(string objectName, TimeSpan duration)
    {
        var expires = DateTimeOffset.UtcNow.Add(duration).ToUnixTimeSeconds();
        var signature = Sign(objectName, expires);

        var request = _http.HttpContext?.Request;
        var baseUrl = request is null ? string.Empty : $"{request.Scheme}://{request.Host}";
        var path = string.Join("/", objectName.Split('/').Select(Uri.EscapeDataString));

        return $"{baseUrl}/api/files/{path}?expires={expires}&sig={signature}";
    }
    
    public Task DeleteQuietlyAsync(string objectName)
    {
        try
        {
            var fullPath = ResolvePath(objectName);
            if (File.Exists(fullPath)) File.Delete(fullPath);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo borrar el archivo {Object}", objectName);
        }

        return Task.CompletedTask;
    }

    public bool IsValidSignature(string objectName, long expires, string? signature)
    {
        if (string.IsNullOrEmpty(signature)) return false;
        if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > expires) return false;

        var expected = Encoding.UTF8.GetBytes(Sign(objectName, expires));
        var provided = Encoding.UTF8.GetBytes(signature);

        return CryptographicOperations.FixedTimeEquals(expected, provided);
    }
    
    public string? FindFile(string objectName)
    {
        try
        {
            var fullPath = ResolvePath(objectName);
            return File.Exists(fullPath) ? fullPath : null;
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }
    
    private string Sign(string objectName, long expires)
    {
        var hash = HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes($"{objectName}\n{expires}"));
        return WebEncoders.Base64UrlEncode(hash);
    }
    
    private string ResolvePath(string objectName)
    {
        var relative = objectName.Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.GetFullPath(Path.Combine(_root, relative));

        if (!fullPath.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidOperationException("Ruta de archivo inválida.");

        return fullPath;
    }
}