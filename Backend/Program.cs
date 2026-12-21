using Backend.DATA;
using Backend.Module.Auth;
using Backend.Module.Materia;
using Backend.Module.Role;
using Backend.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

// Crea el constructor de la aplicación y carga la configuración del entorno.
var builder = WebApplication.CreateBuilder(args);

// Habilita controladores, documentación OpenAPI y los servicios del módulo de autenticación.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddAuthModule();
builder.Services.AddMateriaModule();
builder.Services.AddRoleModule();

// Configura Entity Framework Core para usar PostgreSQL mediante la cadena de conexión.
builder.Services.AddDbContext<DataContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Obtiene la clave JWT; la aplicación no puede iniciar si falta esta configuración crítica.
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("La configuración Jwt:Key es requerida.");

// Registra JWT Bearer y define las reglas usadas para validar cada token recibido.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                if (context.Request.Cookies.TryGetValue("access_token", out var token))
                {
                    context.Token = token;
                }

                return Task.CompletedTask;
            }
        };

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// Habilita la autorización basada en los datos del usuario autenticado.
builder.Services.AddAuthorization();

// Permite solicitudes desde los orígenes declarados en la configuración del frontend.
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Construye la aplicación con todos los servicios registrados.
var app = builder.Build();

// Expone OpenAPI únicamente durante el desarrollo.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Define el orden del pipeline HTTP: HTTPS, CORS, errores, autenticación y autorización.
app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseMiddleware<GlobalExceptionsMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

// Registra las rutas de los controladores y inicia el servidor.
app.MapControllers();

app.Run();
