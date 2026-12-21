using System.ComponentModel.DataAnnotations;

namespace Backend.Module.Auth.Dtos;

/// <summary>
/// Contiene los datos enviados por el cliente para crear una cuenta.
/// </summary>
public class RegisterRequestDtos
{
    // Valida que el nombre exista y tenga una longitud mínima.
    [Required(ErrorMessage = "El Nombre es requerido")]
    [MinLength(3, ErrorMessage = "El campo debe tener al menos 3 caracteres")]
    public required string Nombre { get; set; }  = string.Empty;

    // Valida que el apellido exista y tenga una longitud mínima.
    [Required(ErrorMessage = "El apellido es obligatorio")]
    [MinLength(2, ErrorMessage = "El campo debe tener al menos 2 caracteres")]
    public required string Apellido { get; set; }  = string.Empty;

    // Valida que la matrícula exista y tenga una longitud mínima.
    [Required(ErrorMessage = "La matricula es obligatoria")]
    [MinLength(9, ErrorMessage = "La matricula debe tener al menos 9 caracteres")]
    public required string Matricula { get; set; }  = string.Empty;

    // Exige un correo obligatorio con formato válido.
    [Required(ErrorMessage = "El email es obligatorio")]
    [EmailAddress(ErrorMessage = "El email no es válido")]
    public required string Email { get; set; }  = string.Empty;

    // Exige una contraseña suficientemente larga.
    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres")]
    public required string Password { get; set; }  = string.Empty;

    // Comprueba que la confirmación coincida con la contraseña principal.
    [Required(ErrorMessage = "La confirmación de contraseña es obligatoria")]
    [Compare(nameof(Password), ErrorMessage = "Los campos Password y ConfirmPassword no coinciden.")]
    public required string ConfirmPassword { get; set; }  = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "El rol es obligatorio")]
    public int RoleId { get; set; }
}