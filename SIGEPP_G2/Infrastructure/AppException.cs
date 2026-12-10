namespace SIGEPP_G2.Infrastructure;

public class AppException : Exception
{
    public int StatusCode { get; }
    public string Code { get; }

    public AppException(int statusCode, string message, string code = "error") : base(message)
    {
        StatusCode = statusCode;
        Code = code;
    }

    public static AppException BadRequest(string message, string code = "bad_request") => new(400, message, code);
    public static AppException Unauthorized(string message, string code = "unauthorized") => new(401, message, code);
    public static AppException Forbidden(string message, string code = "forbidden") => new(403, message, code);
    public static AppException NotFound(string message, string code = "not_found") => new(404, message, code);
    public static AppException Conflict(string message, string code = "conflict") => new(409, message, code);
}
