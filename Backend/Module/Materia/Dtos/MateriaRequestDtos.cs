using System.ComponentModel.DataAnnotations;

namespace Backend.Module.Materia.Dtos;

/// <summary>
/// Contiene los datos necesarios para crear o actualizar una materia.
/// </summary>
public class MateriaRequestDtos
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MinLength(3, ErrorMessage = "El nombre debe tener al menos 3 caracteres")]
    [MaxLength(100, ErrorMessage = "El nombre no puede superar 100 caracteres")]
    public required string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código es obligatorio")]
    [MinLength(2, ErrorMessage = "El código debe tener al menos 2 caracteres")]
    [MaxLength(10, ErrorMessage = "El código no puede superar 10 caracteres")]
    public required string Codigo { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "La descripción no puede superar 500 caracteres")]
    public string? Descripcion { get; set; }

    public List<int> UsuarioIds { get; set; } = [];
}
