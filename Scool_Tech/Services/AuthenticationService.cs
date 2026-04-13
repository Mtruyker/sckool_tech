using Microsoft.Extensions.DependencyInjection;
using Scool_Tech.Data.Repositories;
using Scool_Tech.Helpers;
using Scool_Tech.Models;

namespace Scool_Tech.Services;

public class AuthenticationService(IServiceProvider serviceProvider) : IAuthenticationService
{
    public AuthenticatedUser? CurrentUser { get; private set; }

    public async Task<AuthenticatedUser?> LoginAsync(string username, string password)
    {
        using var scope = serviceProvider.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var user = await repository.GetByUsernameAsync(username.Trim());
        if (user is null || user.Employee is null || user.Role is null)
        {
            return null;
        }

        if (!PasswordHasher.VerifyPassword(password, user.PasswordHash))
        {
            return null;
        }

        CurrentUser = new AuthenticatedUser
        {
            UserId = user.Id,
            EmployeeId = user.EmployeeId,
            Username = user.Username,
            FullName = user.Employee.FullName,
            RoleName = user.Role.Name
        };

        return CurrentUser;
    }

    public void Logout()
    {
        CurrentUser = null;
    }
}
