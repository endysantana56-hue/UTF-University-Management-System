namespace Backend.Exceptions;

/// <summary>
/// Indica que la solicitud contiene datos inválidos o incompletos.
/// </summary>
public class BadRequestException(string message) : Exception(message)
{
}