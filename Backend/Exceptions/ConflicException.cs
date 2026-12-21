
namespace Backend.Exceptions;

/// <summary>
/// Indica que la operación entra en conflicto con el estado actual del recurso.
/// </summary>
public class ConflicException(string message) : Exception(message)
{
}