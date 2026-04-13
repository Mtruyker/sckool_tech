using Scool_Tech.Models;

namespace Scool_Tech.Data.Repositories;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
}
