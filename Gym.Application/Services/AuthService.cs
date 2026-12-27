using System.Security.Claims;
using Gym.Application.Interfaces;
using Gym.Domain.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

namespace Gym.Application.Services;

public class AuthService(UserManager<ApplicationUser> users,
                         SignInManager<ApplicationUser> signIn,
                         CodeService codes) : IAuthService
{
    public async Task<SignInResult> LoginAsync(string email, string password, bool remember)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is not null && (await users.GetClaimsAsync(user)).Any(c => c.Type == CodeService.PendingClaim))
        {
            var check = await signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
            if (!check.Succeeded) return check;
            await codes.SendAsync(user, CodeService.Confirm);
            return SignInResult.NotAllowed;
        }
        return await signIn.PasswordSignInAsync(email, password, remember, lockoutOnFailure: true);
    }

    public Task<IEnumerable<AuthenticationScheme>> GetProvidersAsync() =>
        signIn.GetExternalAuthenticationSchemesAsync();

    public AuthenticationProperties ExternalProperties(string provider, string redirectUrl) =>
        signIn.ConfigureExternalAuthenticationProperties(provider, redirectUrl);

    public async Task<string?> ExternalLoginAsync()
    {
        var info = await signIn.GetExternalLoginInfoAsync();
        if (info is null) return "External login failed.";

        var result = await signIn.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, false);
        if (result.Succeeded) return null;
        if (result.IsLockedOut) return "Account is locked.";

        // Google only signs in to an account that already exists, and only for a verified email.
        var email = info.Principal.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrEmpty(email) || !string.Equals(info.Principal.FindFirstValue("email_verified"),
                "true", StringComparison.OrdinalIgnoreCase))
            return "Google did not confirm this email.";

        var user = await users.FindByEmailAsync(email);
        if (user is null) return "No account uses this email. Create an account first.";
        if (await users.IsLockedOutAsync(user)) return "Account is locked or not activated yet.";

        if (!user.EmailConfirmed)
        {
            // Whoever set this password or login never proved they own the email.
            var owner = await users.IsInRoleAsync(user, "Admin")
                && !(await users.GetClaimsAsync(user)).Any(c => c.Type == AdminAccess.UntilClaim);
            if (!owner && await users.HasPasswordAsync(user))
                await users.RemovePasswordAsync(user);
            foreach (var old in await users.GetLoginsAsync(user))
                await users.RemoveLoginAsync(user, old.LoginProvider, old.ProviderKey);
            var pending = (await users.GetClaimsAsync(user)).Where(c => c.Type == CodeService.PendingClaim);
            await users.RemoveClaimsAsync(user, pending.ToList());
            user.EmailConfirmed = true;
            await users.UpdateSecurityStampAsync(user);
        }

        var linked = await users.AddLoginAsync(user, info);
        if (!linked.Succeeded) return linked.Errors.First().Description;
        await signIn.SignInAsync(user, isPersistent: false);
        return null;
    }

    public Task LogoutAsync() => signIn.SignOutAsync();
}
