using Backend.Module.Auth.Repository;
using Backend.Module.Auth.Services;  
using Backend.Module.Auth.Controllers; 


namespace Backend.Module.Auth;

/// <summary>
/// Registra las dependencias específicas del módulo de autenticación.
/// </summary>
public static class AuthModule
{
    /// <summary>
    /// Agrega repositorio, servicios de autenticación y generación de tokens.
    /// </summary>
    public static IServiceCollection AddAuthModule(this IServiceCollection services)
    {
        // Las dependencias usan alcance por solicitud HTTP.
        services.AddScoped<AuthRepository>();
        services.AddScoped<AuthServices>();
        services.AddScoped<JwtServices>();

        return services;
    }
}