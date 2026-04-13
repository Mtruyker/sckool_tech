using Microsoft.EntityFrameworkCore;
using Scool_Tech.Models;

namespace Scool_Tech.Data.Repositories;

public class UserRepository(SchoolDbContext context) : IUserRepository
{
    public Task<User?> GetByUsernameAsync(string username)
    {
        return context.Users
            .Include(x => x.Role)
            .Include(x => x.Employee)
            .FirstOrDefaultAsync(x => x.Username == username && x.IsActive);
    }
}
