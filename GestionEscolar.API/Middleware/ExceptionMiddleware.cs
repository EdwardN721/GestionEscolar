using System.Net;
using System.Text.Json;
using GestionEscolar.Model.Exceptions;
using Serilog;

namespace GestionEscolar.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }catch(Exception ex)
        {
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        int statusCode = (int)HttpStatusCode.InternalServerError;
        string message = "Error interno del servidor.";

        switch (exception)
        {
            case BusinessRuleException businessRule:
                statusCode = (int)HttpStatusCode.BadRequest;
                message = businessRule.Message;
                break;
            case NotFoundException notFoundException:
                statusCode = (int)HttpStatusCode.NotFound;
                message = notFoundException.Message;
                break;
            case UnauthorizedAccessException:
                statusCode = (int)HttpStatusCode.Unauthorized; // 401
                message = "No tienes permisos para realizar esta acción.";
                break;
            default:
                Log.Error(exception, "Error no controlador en el servidor.");
                message = "Ocurrio un error inesperado. Contacte al soporte.";
                break;
        }

        if (statusCode < 500)
        {
            Log.Warning("Validación fallida: {Message}", message);
        }
        
        context.Response.StatusCode = statusCode;

        var response = new
        {
            StatusCode = statusCode,
            Message = message,
            Detailed = exception.Message
        };
        
        var jsonOption = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var json = JsonSerializer.Serialize(response, jsonOption);
        
        await context.Response.WriteAsync(json);
    }
}