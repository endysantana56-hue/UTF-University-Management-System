using Backend.Module.Role.Dtos;
using Backend.Module.Role.Repository;

namespace Backend.Module.Role.Services;

/// <summary>
/// Coordina las operaciones de consulta de roles.
/// </summary>
public class RoleServices(RoleRepository roleRepository)
{
    private readonly RoleRepository _roleRepository = roleRepository;

    public async Task<List<RoleResponseDtos>> GetAll()
    {
        var roles = await _roleRepository.GetAll();

        return roles
            .Select(role => new RoleResponseDtos
            {
                Id = role.Id,
                Nombre = role.Nombre
            })
            .ToList();
    }
}
