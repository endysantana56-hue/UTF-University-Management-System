namespace Backend.Exceptions;

/// <summary>
/// Indica que las credenciales proporcionadas no permiten acceder al recurso.
/// </summary>
public class UnauthorizedException(string message) : Exception(message)
{}
