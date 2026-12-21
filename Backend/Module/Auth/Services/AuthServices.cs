using Backend.Module.Auth.Repository;
using Backend.Module.Auth.Dtos;
using Backend.Module.Auth.Entities;
using Backend.Exceptions;
using Backend.Module.Role.Repository;

namespace Backend.Module.Auth.Services;

/// <summary>
/// Coordina las reglas de negocio relacionadas con registro y autenticación.
/// </summary>
public class AuthServices(
    AuthRepository authRepository,
    JwtServices jwtServices,
    RoleRepository roleRepository)
{
    private readonly AuthRepository _authRepository = authRepository;
    private readonly JwtServices _jwtServices = jwtServices;
    private readonly RoleRepository _roleRepository = roleRepository;
    /// <summary>
    /// Valida los datos de registro, cifra la contraseña y guarda el usuario.
    /// </summary>
    public async Task Register(RegisterRequestDtos registerRequestDtos)
    {
        // Evita crear cuentas cuando la confirmación no coincide con la contraseña.
        if (registerRequestDtos.Password != registerRequestDtos.ConfirmPassword)
        {
            throw new ConflicException("Las contraseñas no coinciden");
        }

        bool isEmailRegistered = await _authRepository.ConfirmEmail(registerRequestDtos.Email);

        // Impide que una dirección de correo pertenezca a varias cuentas.
        if (isEmailRegistered)
        {
            throw new BadRequestException("El correo electrónico ya está registrado");
        }

        var role = await _roleRepository.GetById(registerRequestDtos.RoleId)
            ?? throw new BadRequestException("El rol seleccionado no es válido");

        // Construye la entidad con un identificador público único y contraseña cifrada.
        var user = new User
        {
            Uuid = Guid.NewGuid(),
            Nombre = registerRequestDtos.Nombre,
            Apellido = registerRequestDtos.Apellido,
            Matricula = registerRequestDtos.Matricula,
            Email = registerRequestDtos.Email,
            Password = BCrypt.Net.BCrypt.HashPassword(registerRequestDtos.Password),
            Role = role
        };

        // Persiste el usuario mediante el repositorio.
        await _authRepository.Register(user);
    }

    /// <summary>
    /// Consulta si una dirección de correo ya existe en la base de datos.
    /// </summary>
    public Task<bool> ConfirmEmail(string email)
    {
        return _authRepository.ConfirmEmail(email);
    }

    /// <summary>
    /// Autentica al usuario y devuelve el token de acceso generado.
    /// </summary>
    public async Task<LoginResponseDtos> Login(LoginRequestDtos loginRequestDtos)
    {
        // Busca el usuario por correo; si no existe, rechaza el acceso.
        var user = await _authRepository.FindOneByEmail(loginRequestDtos.Email)
                   ?? throw new Exception("Usuario no encontrado");

        // Compara la contraseña enviada con el hash almacenado.
        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginRequestDtos.Password, user.Password);

        // Usa el mismo mensaje para correo o contraseña inválidos.
        if (!isPasswordValid)
        {
            throw new UnauthorizedException("Contraseña o correo electrónico incorrectos");
        }

        // Crea el token con la identidad del usuario autenticado.
        var token = _jwtServices.GenerateToken(user);

        return new LoginResponseDtos
        {
            Token = token,
            Uuid = user.Uuid,
            Nombre = user.Nombre,
            Role = user.Role.Nombre
        };
    }
}