using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Backend.Module.Auth.Entities;

namespace Backend.Module.Auth.Services;

/// <summary>
/// Genera tokens JWT firmados para los usuarios autenticados.
/// </summary>
public class JwtServices(IConfiguration configuration)
{
    private readonly IConfiguration _configuration = configuration;
    /// <summary>
    /// Crea un token con identidad, correo, expiración y firma HMAC SHA-256.
    /// </summary>
    public string GenerateToken(User user)
    {
        // Lee las opciones de seguridad desde la configuración de la aplicación.
        var key = _configuration["Jwt:Key"];
        var durationInMinutes = _configuration.GetValue<int>("Jwt:DurationInMinutes");

        // Rechaza claves débiles para evitar tokens fácilmente comprometidos.
        if (string.IsNullOrWhiteSpace(key) || key.Length < 32)
        {
            throw new InvalidOperationException("La configuración JWT es inválida. Debe existir una clave de al menos 32 caracteres.");
        }

        // Rechaza duraciones inválidas que podrían producir tokens sin expiración útil.
        if (durationInMinutes <= 0)
        {
            throw new InvalidOperationException("La configuración JWT es inválida. DuraciónInMinutes debe ser mayor que cero.");
        }

        // Incluye identificador, nombre y correo como información verificable del usuario.
        Claim[] claims =
        [
            new(ClaimTypes.NameIdentifier, user.Uuid.ToString()),
            new(ClaimTypes.Name, user.Nombre),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.Nombre)
        ];

        // Configura la firma simétrica con la clave secreta.
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        // Construye el token con emisor, audiencia, claims y fecha de expiración.
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(durationInMinutes),
            signingCredentials: credentials
        );

        // Convierte el objeto JWT a su representación textual.
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}