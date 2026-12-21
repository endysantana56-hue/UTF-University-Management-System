using Backend.Exceptions;
using Backend.Module.Auth.Entities;
using Backend.Module.Materia.Dtos;
using MateriaEntity = Backend.Module.Materia.Entities.Materia;
using Backend.Module.Materia.Repository;

namespace Backend.Module.Materia.Services;

/// <summary>
/// Coordina las reglas de negocio del CRUD de materias.
/// </summary>
public class MateriaServices(MateriaRepository materiaRepository)
{
    private readonly MateriaRepository _materiaRepository = materiaRepository;

    public async Task<List<MateriaResponseDtos>> GetAll()
    {
        var materias = await _materiaRepository.GetAll();
        return materias.Select(ToResponse).ToList();
    }

    public async Task<MateriaResponseDtos> GetById(int id)
    {
        var materia = await FindMateria(id);
        return ToResponse(materia);
    }

    public async Task<MateriaResponseDtos> Create(MateriaRequestDtos request)
    {
        await ValidateCodigo(request.Codigo);
        var usuarios = await ValidateUsuarios(request.UsuarioIds);

        var materia = new MateriaEntity
        {
            Nombre = request.Nombre.Trim(),
            Codigo = request.Codigo.Trim(),
            Descripcion = NormalizeDescripcion(request.Descripcion),
            Usuarios = usuarios
        };

        await _materiaRepository.Add(materia);
        return ToResponse(materia);
    }

    public async Task<MateriaResponseDtos> Update(int id, MateriaRequestDtos request)
    {
        var materia = await FindMateria(id);
        await ValidateCodigo(request.Codigo, id);
        var usuarios = await ValidateUsuarios(request.UsuarioIds);

        materia.Nombre = request.Nombre.Trim();
        materia.Codigo = request.Codigo.Trim();
        materia.Descripcion = NormalizeDescripcion(request.Descripcion);
        materia.Usuarios.Clear();

        foreach (var usuario in usuarios)
        {
            materia.Usuarios.Add(usuario);
        }

        await _materiaRepository.Update();
        return ToResponse(materia);
    }

    public async Task Delete(int id)
    {
        var materia = await FindMateria(id);
        await _materiaRepository.Delete(materia);
    }

    public async Task Enroll(int materiaId, Guid userUuid)
    {
        var materia = await FindMateria(materiaId);
        var usuario = await _materiaRepository.GetUserByUuid(userUuid)
            ?? throw new UnauthorizedException("Usuario no encontrado");

        if (materia.Usuarios.Any(existing => existing.Id == usuario.Id))
        {
            return;
        }

        materia.Usuarios.Add(usuario);
        await _materiaRepository.Update();
    }

    private async Task<MateriaEntity> FindMateria(int id)
    {
        return await _materiaRepository.GetById(id)
            ?? throw new NotFoundException("Materia no encontrada");
    }

    private async Task ValidateCodigo(string codigo, int? excludedId = null)
    {
        var normalizedCodigo = codigo.Trim();

        if (await _materiaRepository.ExistsCodigo(normalizedCodigo, excludedId))
        {
            throw new ConflicException("Ya existe una materia con ese código");
        }
    }

    private async Task<List<User>> ValidateUsuarios(List<int> usuarioIds)
    {
        var distinctIds = usuarioIds.Distinct().ToList();
        var usuarios = await _materiaRepository.GetUsersByIds(distinctIds);

        if (usuarios.Count != distinctIds.Count)
        {
            throw new BadRequestException("Uno o más usuarios asociados no existen");
        }

        return usuarios;
    }

    private static string? NormalizeDescripcion(string? descripcion)
    {
        return string.IsNullOrWhiteSpace(descripcion)
            ? null
            : descripcion.Trim();
    }

    private static MateriaResponseDtos ToResponse(MateriaEntity materia)
    {
        return new MateriaResponseDtos
        {
            Id = materia.Id,
            Nombre = materia.Nombre,
            Codigo = materia.Codigo,
            Descripcion = materia.Descripcion,
            Usuarios = materia.Usuarios
                .Select(usuario => new MateriaUsuarioResponseDtos
                {
                    Id = usuario.Id,
                    Uuid = usuario.Uuid,
                    Nombre = usuario.Nombre,
                    Apellido = usuario.Apellido,
                    Matricula = usuario.Matricula,
                    Email = usuario.Email
                })
                .OrderBy(usuario => usuario.Nombre)
                .ToList()
        };
    }
}
