namespace Backend.Exceptions;

/// <summary>
/// Indica que el usuario autenticado no tiene permiso para realizar la operación.
/// </summary>
public class ForbiddenException(string message) : Exception(message)
{
}