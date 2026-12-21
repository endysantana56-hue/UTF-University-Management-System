using Backend.Module.Auth.Entities;

namespace Backend.Module.Materia.Entities;

/// <summary>
/// Representa una materia académica.
/// </summary>
public class Materia
{
    public int Id { get; set; }

    public required string Nombre { get; set; } = string.Empty;

    public required string Codigo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public ICollection<User> Usuarios { get; set; } = [];
}
