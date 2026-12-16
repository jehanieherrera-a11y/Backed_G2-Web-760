using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using SIGEPP_G2.Infrastructure;
using SIGEPP_G2.Services;

namespace SIGEPP_G2.Controllers;

[ApiController]
[Route("api/files")]
public class FilesController(LocalStorageService storage): ControllerBase
{
    private static readonly FileExtensionContentTypeProvider ContentTypes= new();

    [HttpGet("{**path}")]
    [AllowAnonymous]
    public IActionResult Get(string path, [FromQuery] long expires, [FromQuery] string? sig)
    {
        if (!storage.IsValidSignature(path, expires, sig))
            throw AppException.Forbidden("El enlace no es valido o ya expiró.", "invalid_link");
        
        var fullPath = storage.FindFile(path) ?? throw AppException.NotFound("El archivo no existe.");

        if (!ContentTypes.TryGetContentType(fullPath, out var contentType)) 
            contentType = "application/octet-stream";
        
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PhysicalFile(fullPath, contentType);
    }
}