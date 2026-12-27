using System.Globalization;
using System.Security.Claims;
using Gym.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Gym.Application.Services;

public record AdminCandidate(string UserId, string Name, string Email, DateTime? UntilUtc);

// Temporary Admin role for a member or trainer. An admin without the claim is the owner.
public class AdminAccess(UserManager<ApplicationUser> users)
{
    public const string UntilClaim = "admin_until";

    public static bool IsTemporary(ClaimsPrincipal user) => user.HasClaim(c => c.Type == UntilClaim);

    public static bool Expired(ClaimsPrincipal user) =>
        user.FindFirst(UntilClaim) is { } claim && Read(claim.Value) <= DateTime.UtcNow;

    public async Task<List<AdminCandidate>> CurrentAsync()
    {
        var list = new List<AdminCandidate>();
        foreach (var user in await HoldersAsync())
        {
            var claim = (await users.GetClaimsAsync(user)).First(c => c.Type == UntilClaim);
            if (Read(claim.Value) <= DateTime.UtcNow) await RevokeAsync(user.Id);
            else list.Add(Row(user, Read(claim.Value)));
        }
        return list;
    }

    private async Task<List<ApplicationUser>> HoldersAsync()
    {
        var holders = new List<ApplicationUser>();
        foreach (var user in await users.GetUsersInRoleAsync("Admin"))
            if ((await users.GetClaimsAsync(user)).Any(c => c.Type == UntilClaim)) holders.Add(user);
        return holders;
    }

    // Active members and trainers with a proven or gym-made account.
    public async Task<List<AdminCandidate>> CandidatesAsync()
    {
        var list = new List<AdminCandidate>();
        foreach (var user in users.Users.Where(u => u.PersonId != null).ToList())
            if (await CanReceiveAsync(user)) list.Add(Row(user, null));
        return list.OrderBy(c => c.Name).ToList();
    }

    public async Task<string?> GrantAsync(string userId, DateTime untilUtc)
    {
        if (untilUtc <= DateTime.UtcNow) return "Choose a date in the future.";
        var user = await users.FindByIdAsync(userId);
        if (user is null || !await CanReceiveAsync(user)) return "This account cannot be made an admin.";

        var claim = new Claim(UntilClaim, untilUtc.ToString("O", CultureInfo.InvariantCulture));
        var added = await users.AddClaimAsync(user, claim);
        if (added.Succeeded) added = await users.AddToRoleAsync(user, "Admin");
        return added.Succeeded ? null : added.Errors.First().Description;
    }

    // Never touches the owner: only accounts that carry the claim.
    public async Task RevokeAsync(string userId)
    {
        var user = await users.FindByIdAsync(userId);
        if (user is null) return;
        var claims = (await users.GetClaimsAsync(user)).Where(c => c.Type == UntilClaim).ToList();
        if (claims.Count == 0) return;
        // Role first: if this stops half way, the account never looks like an owner.
        if (await users.IsInRoleAsync(user, "Admin")) await users.RemoveFromRoleAsync(user, "Admin");
        await users.RemoveClaimsAsync(user, claims);
    }

    private async Task<bool> CanReceiveAsync(ApplicationUser user) =>
        user.PersonId is not null
        && !await users.IsInRoleAsync(user, "Admin")
        && !await users.IsLockedOutAsync(user)
        && !(await users.GetClaimsAsync(user)).Any(c => c.Type == CodeService.PendingClaim);

    private static AdminCandidate Row(ApplicationUser u, DateTime? until) =>
        new(u.Id, $"{u.FirstName} {u.LastName}".Trim(), u.Email!, until);

    private static DateTime Read(string value) =>
        DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var date)
            ? date : DateTime.MinValue;
}
