using Scool_Tech.Models;

namespace Scool_Tech.Services;

public interface IAuthenticationService
{
    AuthenticatedUser? CurrentUser { get; }
    Task<AuthenticatedUser?> LoginAsync(string username, string password);
    void Logout();
}
