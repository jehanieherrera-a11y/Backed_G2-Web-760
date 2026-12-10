using Microsoft.AspNetCore.Mvc;

namespace SIGEPP_G2.Infrastructure;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger,
    IHostEnvironment env)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted) throw;
            await WriteErrorAsync(context, ex);
        }
    }
  private async Task WriteErrorAsync(HttpContext context, Exception ex)
    {
        int status;
        string title;
        string code;

        switch (ex)
        {
            case AppException app:
                status = app.StatusCode;
                title = app.Message;
                code = app.Code;
                logger.LogWarning("Error de negocio {Code}: {Message}", app.Code, app.Message);
                break;

            default:
                status = StatusCodes.Status500InternalServerError;
                title = "Ocurrió un error inesperado en el servidor.";
                code = "server_error";
                logger.LogError(ex, "Error no controlado en {Path}", context.Request.Path);
                break;
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Instance = context.Request.Path
        };
        problem.Extensions["code"] = code;

        // El detalle técnico solo se muestra en desarrollo
        if (status == 500 && env.IsDevelopment())
            problem.Detail = ex.ToString();

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(problem);
    }
}
