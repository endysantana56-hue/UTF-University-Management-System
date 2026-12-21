using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Backend.Module.Auth.Services;
using Backend.Module.Auth.Dtos;

namespace Backend.Module.Auth.Controllers;

/// <summary>
/// Expone los endpoints HTTP para registrar usuarios e iniciar sesión.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
public class AuthController(AuthServices authServices) : ControllerBase
{
    private readonly AuthServices _authServices = authServices;

    /// <summary>
    /// Recibe los datos de registro y crea una nueva cuenta.
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequestDtos registerRequestDtos)
    {
        // El servicio valida, cifra la contraseña y persiste el usuario.
        await _authServices.Register(registerRequestDtos);
        return Ok(new { message = "Usuario registrado exitosamente" });
    }

    /// <summary>
    /// Valida las credenciales y entrega un token JWT mediante una cookie segura.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDtos loginRequestDtos)
    {
        // El servicio verifica el usuario y genera el token.
        var response = await _authServices.Login(loginRequestDtos);

        // Obtiene la duración configurada para que la cookie tenga el mismo tiempo de vida.
        var durationInMinutes = HttpContext.RequestServices
            .GetRequiredService<IConfiguration>()
            .GetValue<int>("Jwt:DurationInMinutes");

        // Guarda el token en una cookie HTTP-only para impedir su lectura desde JavaScript.
        Response.Cookies.Append("access_token", response.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/",
            Expires = DateTime.UtcNow.AddMinutes(durationInMinutes)
        });
        return Ok(new
        {
            message = "Inicio de sesión exitoso",
            token = response.Token,
            uuid = response.Uuid,
            nombre = response.Nombre,
            role = response.Role
        });
    }

    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("access_token", new CookieOptions
        {
            Path = "/"
        });

        return Ok(new { message = "Sesión cerrada correctamente" });
    }
}