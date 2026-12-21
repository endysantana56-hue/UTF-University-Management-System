using Backend.Module.Auth.Entities;
using Backend.Module.Materia.Entities;
using Backend.Module.Role.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.DATA;

/// <summary>
/// Representa el contexto de Entity Framework Core y la conexión con la base de datos.
/// </summary>
public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    /// <summary>
    /// Proporciona acceso a la colección de usuarios almacenados.
    /// </summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>
    /// Proporciona acceso a la colección de materias almacenadas.
    /// </summary>
    public DbSet<Materia> Materias => Set<Materia>();

    public DbSet<Role> Roles => Set<Role>();

    /// <summary>
    /// Define las claves, tamaños y restricciones únicas del modelo de usuario.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            // Usa el identificador numérico como clave primaria.
            entity.HasKey(user => user.Id);

            // Limita la longitud de los datos personales y credenciales.
            entity.Property(user => user.Nombre)
                .HasMaxLength(100);

            entity.Property(user => user.Apellido)
                .HasMaxLength(100);

            entity.Property(user => user.Matricula)
                .HasMaxLength(320);

            entity.Property(user => user.Email)
                .HasMaxLength(320);

            entity.Property(user => user.Password)
                .HasMaxLength(60);

            entity.HasOne(user => user.Role)
                .WithMany(role => role.Usuarios)
                .HasForeignKey(user => user.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Impide registros duplicados de identificadores y datos de acceso.
            entity.HasIndex(user => user.Uuid)
                .IsUnique();

            entity.HasIndex(user => user.Matricula)
                .IsUnique();

            entity.HasIndex(user => user.Email)
                .IsUnique();
        });

        modelBuilder.Entity<Materia>(entity =>
        {
            entity.HasKey(materia => materia.Id);

            entity.Property(materia => materia.Nombre)
                .HasMaxLength(100);

            entity.Property(materia => materia.Codigo)
                .HasMaxLength(50);

            entity.Property(materia => materia.Descripcion)
                .HasMaxLength(500);

            entity.HasIndex(materia => materia.Codigo)
                .IsUnique();

            entity.HasMany(materia => materia.Usuarios)
                .WithMany(user => user.Materias)
                .UsingEntity(join =>
                    join.ToTable("MateriaUsuarios"));
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(role => role.Id);

            entity.Property(role => role.Nombre)
                .HasMaxLength(20);

            entity.HasIndex(role => role.Nombre)
                .IsUnique();

            entity.HasData(
                new Role { Id = 1, Nombre = "Estudiante" },
                new Role { Id = 2, Nombre = "Profesor" });
        });
    }
}
