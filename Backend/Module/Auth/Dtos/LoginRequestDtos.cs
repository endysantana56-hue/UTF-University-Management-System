

namespace Backend.Module.Auth.Dtos;

/// <summary>
/// Contiene las credenciales necesarias para iniciar sesión.
/// </summary>
public class LoginRequestDtos
{
    /// <summary>
    /// Correo electrónico asociado a la cuenta.
    /// </summary>
    public required string Email { get; set; } = string.Empty;

    /// <summary>
    /// Contraseña sin cifrar enviada por el cliente.
    /// </summary>
    public required string Password { get; set; } = string.Empty;
}