

namespace Backend.Module.Auth.Dtos;

/// <summary>
/// Representa la respuesta enviada después de una autenticación correcta.
/// </summary>
public class LoginResponseDtos
{
    /// <summary>
    /// Token JWT que autoriza las solicitudes posteriores.
    /// </summary>
    public required string Token { get; set; } = string.Empty;

    public Guid Uuid { get; set; }

    public required string Nombre { get; set; } = string.Empty;

    public required string Role { get; set; } = string.Empty;
}