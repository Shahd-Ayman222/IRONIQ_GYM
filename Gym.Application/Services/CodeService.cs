using System.Security.Cryptography;
using System.Text;
using Gym.Application.Interfaces;
using Gym.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Gym.Application.Services;

// Six-digit email codes: 10 minutes, 5 tries, one use.
// Kept in the database (AspNetUserTokens), so a server restart does not lose them.
public class CodeService(UserManager<ApplicationUser> users, IEmailSender mail)
{
    public const string Confirm = "confirm";
    public const string Reset = "reset";
    // Claim on a self sign-up whose email is not proven yet.
    public const string PendingClaim = "email_pending";

    private const string Provider = "IroniqCode";
    private static readonly TimeSpan Life = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(30);

    // Stored as "hash|sent (UTC ticks)|tries".
    private sealed record Entry(string Hash, DateTime SentUtc, int Tries)
    {
        public override string ToString() => $"{Hash}|{SentUtc.Ticks}|{Tries}";

        public static Entry? Parse(string? value) =>
            value?.Split('|') is [var hash, var sent, var tries]
                ? new(hash, new DateTime(long.Parse(sent), DateTimeKind.Utc), int.Parse(tries))
                : null;
    }

    // A new code replaces the old one.
    public async Task SendAsync(ApplicationUser user, string purpose)
    {
        var old = Entry.Parse(await users.GetAuthenticationTokenAsync(user, Provider, purpose));
        if (old is not null && DateTime.UtcNow - old.SentUtc < Wait) return;

        var code = RandomNumberGenerator.GetInt32(1_000_000).ToString("D6");
        var saved = await users.SetAuthenticationTokenAsync(user, Provider, purpose,
            new Entry(Hash(code), DateTime.UtcNow, 0).ToString());
        if (!saved.Succeeded) return;

        mail.Send(user.Email!, "IRONIQ verification code",
            $"Your code is {code}. It is valid for 10 minutes and replaces any earlier code. If you did not ask for it, ignore this email.");
    }

    public async Task<bool> CheckAsync(ApplicationUser user, string purpose, string code)
    {
        var entry = Entry.Parse(await users.GetAuthenticationTokenAsync(user, Provider, purpose));
        if (entry is null || entry.Tries >= 5 || DateTime.UtcNow - entry.SentUtc > Life) return false;

        // Count the try before comparing; a parallel request fails to save and is refused.
        var counted = await users.SetAuthenticationTokenAsync(user, Provider, purpose,
            (entry with { Tries = entry.Tries + 1 }).ToString());
        if (!counted.Succeeded || entry.Hash != Hash(code.Trim())) return false;

        return (await users.RemoveAuthenticationTokenAsync(user, Provider, purpose)).Succeeded;
    }

    private static string Hash(string code) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));
}
