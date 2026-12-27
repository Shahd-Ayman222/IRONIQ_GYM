using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

namespace Gym.Application.Interfaces;

public interface IAuthService
{
    Task<SignInResult> LoginAsync(string email, string password, bool remember);
    Task<IEnumerable<AuthenticationScheme>> GetProvidersAsync();
    AuthenticationProperties ExternalProperties(string provider, string redirectUrl);
    Task<string?> ExternalLoginAsync();
    Task LogoutAsync();
}
