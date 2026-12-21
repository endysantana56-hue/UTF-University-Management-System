using System.Text.Json;

namespace Backend.Exceptions;

/// <summary>
/// Captura excepciones no controladas y las convierte en respuestas JSON consistentes.
/// </summary>
public class GlobalExceptionsMiddleware(RequestDelegate next)
{
    public readonly RequestDelegate _next = next;

    /// <summary>
    /// Ejecuta el siguiente middleware y gestiona cualquier excepción producida.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    /// <summary>
    /// Asigna el código HTTP correspondiente y serializa el mensaje de error.
    /// </summary>
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
          
        // Traduce cada excepción de dominio a su estado HTTP apropiado.
        var statusCode = exception switch
        {
            NotFoundException => StatusCodes.Status404NotFound,
            BadRequestException => StatusCodes.Status400BadRequest,
            ConflicException => StatusCodes.Status409Conflict,
            ForbiddenException => StatusCodes.Status403Forbidden,
            UnauthorizedException => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status500InternalServerError
        };

        context.Response.StatusCode = statusCode;

        // Devuelve una estructura estable que el frontend puede mostrar al usuario.
        var response = new
        {
            status = statusCode,
            message = exception.Message
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}