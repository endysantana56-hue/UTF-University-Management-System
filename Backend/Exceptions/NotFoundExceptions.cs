namespace Backend.Exceptions;

/// <summary>
/// Indica que el recurso solicitado no existe.
/// </summary>
public class NotFoundException(string message) : Exception(message)
{
}