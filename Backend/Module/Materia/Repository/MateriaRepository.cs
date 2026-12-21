using Backend.DATA;
using Backend.Module.Auth.Entities;
using MateriaEntity = Backend.Module.Materia.Entities.Materia;
using Microsoft.EntityFrameworkCore;

namespace Backend.Module.Materia.Repository;


public class MateriaRepository(DataContext dataContext)
{
    private readonly DataContext _dataContext = dataContext;

    public async Task<List<MateriaEntity>> GetAll()
    {
        return await _dataContext.Materias
            .Include(materia => materia.Usuarios)
            .AsNoTracking()
            .OrderBy(materia => materia.Nombre)
            .ToListAsync();
    }

    public Task<MateriaEntity?> GetById(int id)
    {
        return _dataContext.Materias
            .Include(materia => materia.Usuarios)
            .FirstOrDefaultAsync(materia => materia.Id == id);
    }

    public Task<bool> ExistsCodigo(string codigo, int? excludedId = null)
    {
        return _dataContext.Materias.AnyAsync(materia =>
            materia.Codigo == codigo &&
            (!excludedId.HasValue || materia.Id != excludedId.Value));
    }

    public async Task<List<User>> GetUsersByIds(List<int> ids)
    {
        var distinctIds = ids.Distinct().ToList();

        return await _dataContext.Users
            .Where(user => distinctIds.Contains(user.Id))
            .ToListAsync();
    }

    public Task<User?> GetUserByUuid(Guid uuid)
    {
        return _dataContext.Users.FirstOrDefaultAsync(user => user.Uuid == uuid);
    }

    public async Task Add(MateriaEntity materia)
    {
        _dataContext.Materias.Add(materia);
        await _dataContext.SaveChangesAsync();
    }

    public async Task Update()
    {
        await _dataContext.SaveChangesAsync();
    }

    public async Task Delete(MateriaEntity materia)
    {
        _dataContext.Materias.Remove(materia);
        await _dataContext.SaveChangesAsync();
    }
}
