using Backend.Module.Auth.Entities;

namespace Backend.Module.Role.Entities;

/// <summary>
/// Representa un rol disponible para los usuarios del sistema.
/// </summary>
public class Role
{
    public int Id { get; set; }

    public required string Nombre { get; set; } = string.Empty;

    public ICollection<User> Usuarios { get; set; } = [];
}
