namespace Backend.Module.Role.Dtos;

/// <summary>
/// Representa un rol devuelto por la API.
/// </summary>
public class RoleResponseDtos
{
    public int Id { get; set; }

    public required string Nombre { get; set; } = string.Empty;
}
