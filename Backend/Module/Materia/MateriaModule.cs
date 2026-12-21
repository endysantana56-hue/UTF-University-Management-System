using Backend.Module.Materia.Repository;
using Backend.Module.Materia.Services;

namespace Backend.Module.Materia;

/// <summary>
/// Registra las dependencias del módulo de materias.
/// </summary>
public static class MateriaModule
{
    public static IServiceCollection AddMateriaModule(this IServiceCollection services)
    {
        services.AddScoped<MateriaRepository>();
        services.AddScoped<MateriaServices>();

        return services;
    }
}
