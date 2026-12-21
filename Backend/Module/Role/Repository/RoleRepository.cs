using Backend.DATA;
using Microsoft.EntityFrameworkCore;
using RoleEntity = Backend.Module.Role.Entities.Role;

namespace Backend.Module.Role.Repository;

/// <summary>
/// Encapsula las consultas de roles.
/// </summary>
public class RoleRepository(DataContext dataContext)
{
    private readonly DataContext _dataContext = dataContext;

    public Task<List<RoleEntity>> GetAll()
    {
        return _dataContext.Roles
            .AsNoTracking()
            .OrderBy(role => role.Id)
            .ToListAsync();
    }

    public Task<RoleEntity?> GetById(int id)
    {
        return _dataContext.Roles.FirstOrDefaultAsync(role => role.Id == id);
    }
}
