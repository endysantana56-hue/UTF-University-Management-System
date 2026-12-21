namespace Backend.Module.Materia.Dtos;

/// <summary>
/// Representa una materia devuelta por la API.
/// </summary>
public class MateriaResponseDtos
{
    public int Id { get; set; }

    public required string Nombre { get; set; } = string.Empty;

    public required string Codigo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public List<MateriaUsuarioResponseDtos> Usuarios { get; set; } = [];
}

/// <summary>
/// Representa un usuario asociado a una materia.
/// </summary>
public class MateriaUsuarioResponseDtos
{
    public int Id { get; set; }

    public Guid Uuid { get; set; }

    public required string Nombre { get; set; } = string.Empty;

    public required string Apellido { get; set; } = string.Empty;

    public required string Matricula { get; set; } = string.Empty;

    public required string Email { get; set; } = string.Empty;
}
