using Gym.Domain.Entities;
using Gym.Domain.Enums;

namespace Gym.Application.Interfaces;

public record SignUpInput(PersonInput Person, string Password, TrainerSpecialty? TrainerSpecialty);
public record PasswordLink(string UserId, string Token);

public interface IAccountService
{
    // Self sign-up. An email code is sent; a trainer also waits for the admin.
    Task<Result> SignUpAsync(SignUpInput input);
    // Someone who came in with Google / Facebook and has no member file yet.
    Task<Result> CompleteExternalAsync(ApplicationUser user, string name, string phone);

    // Login of a person added by the admin (no password until they use their link).
    Task<Result> CreateForAsync(User person);
    Task<Result> SyncAsync(User person);
    Task<Result> DeleteForAsync(int personId);
    Task<Result> SetBlockedAsync(int personId, bool blocked);
    Task<PasswordLink?> PasswordLinkAsync(int personId);
    Task<Result> SetPasswordAsync(string userId, string token, string password);

    // Email codes: sign-up confirmation and forgot password.
    Task SendCodeAsync(string email, string purpose);
    Task<bool> ConfirmEmailAsync(string email, string code);
    Task<PasswordLink?> VerifyResetCodeAsync(string email, string code);

    // The signed-in user's own account.
    Task<Result> UpdateAccountAsync(ApplicationUser user, string firstName, string lastName, string email, string? phone);
    Task<Result> ChangePasswordAsync(ApplicationUser user, string current, string next);
}
