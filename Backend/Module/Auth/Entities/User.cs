
using MateriaEntity = Backend.Module.Materia.Entities.Materia;
using RoleEntity = Backend.Module.Role.Entities.Role;

namespace Backend.Module.Auth.Entities;

/// <summary>
/// Representa un usuario registrado en el sistema.
/// </summary>
public class User
{
    /// <summary>
    /// Identificador interno autogenerado por la base de datos.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Identificador público único usado en los claims del token.
    /// </summary>
    public Guid Uuid { get; init; }

    /// <summary>
    /// Nombre de pila del usuario.
    /// </summary>
    public required string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Apellido del usuario.
    /// </summary>
    public required string Apellido { get; set; } = string.Empty;

    /// <summary>
    /// Matrícula institucional del usuario.
    /// </summary>
    public required string Matricula { get; set; } = string.Empty;

    /// <summary>
    /// Correo electrónico usado para iniciar sesión.
    /// </summary>
    public required string Email { get; set; } = string.Empty;

    /// <summary>
    /// Hash BCrypt de la contraseña del usuario.
    /// </summary>
    public required string Password { get; set; } = string.Empty;

    public int RoleId { get; set; }

    public required RoleEntity Role { get; set; }

    /// <summary>
    /// Materias asociadas al usuario.
    /// </summary>
    public ICollection<MateriaEntity> Materias { get; set; } = [];
}