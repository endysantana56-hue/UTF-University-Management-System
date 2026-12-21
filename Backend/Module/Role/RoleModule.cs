using Backend.Module.Role.Repository;
using Backend.Module.Role.Services;

namespace Backend.Module.Role;

/// <summary>
/// Registra las dependencias del módulo de roles.
/// </summary>
public static class RoleModule
{
    public static IServiceCollection AddRoleModule(this IServiceCollection services)
    {
        services.AddScoped<RoleRepository>();
        services.AddScoped<RoleServices>();

        return services;
    }
}
