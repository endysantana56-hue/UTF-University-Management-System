using Backend.DATA;
using Backend.Module.Auth.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Module.Auth.Repository;

/// <summary>
/// Encapsula las operaciones de lectura y escritura de usuarios en la base de datos.
/// </summary>
public class AuthRepository(DataContext dataContext)
{
    private readonly DataContext _dataContext = dataContext;
    /// <summary>
    /// Agrega un usuario al contexto y confirma los cambios en la base de datos.
    /// </summary>
    public async Task Register(User user)
    {
        _dataContext.Users.Add(user);
        await _dataContext.SaveChangesAsync();
    }

    /// <summary>
    /// Comprueba si el correo indicado ya está asociado a una cuenta.
    /// </summary>
    public Task<bool> ConfirmEmail(string email)
    {
        return _dataContext.Users.AnyAsync(u => u.Email == email);
    }

    /// <summary>
    /// Busca el primer usuario que coincida con el correo indicado.
    /// </summary>
    public Task<User?> FindOneByEmail(string email)
    {
        return _dataContext.Users
            .Include(user => user.Role)
            .FirstOrDefaultAsync(user => user.Email == email);
    }
}