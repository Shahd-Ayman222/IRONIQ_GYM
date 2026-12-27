using System.Security.Claims;
using Gym.Application.Interfaces;
using Gym.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Gym.Application.Services;

public class AccountService(UserManager<ApplicationUser> users,
                            SignInManager<ApplicationUser> signIn,
                            IMemberRepository members,
                            ITrainerRepository trainers,
                            IPersonRepository people,
                            IUnitOfWork unit,
                            CodeService codes) : IAccountService
{
    public async Task<Result> SignUpAsync(SignUpInput input)
    {
        ApplicationUser? account = null;
        var isTrainer = input.TrainerSpecialty is not null;

        var result = await unit.InTransactionAsync(async () =>
        {
            var check = await PersonRules.CheckAsync(people, input.Person, 0);
            // A file opened at the desk is never handed to whoever types its email.
            if (check.Field is "Email" or "Phone" && check.Error!.EndsWith("already used."))
                return check with { Error = check.Error + " Ask the gym for your password link." };
            if (!check.Ok) return check;
            if (await users.FindByEmailAsync(input.Person.Email.Trim()) is not null)
                return new("This email is already used.", "Email");

            User person;
            var today = DateOnly.FromDateTime(Gym.Application.AppClock.Today);
            if (isTrainer)
            {
                var trainer = new Trainer { HireDate = today, Specialty = input.TrainerSpecialty!.Value, IsActive = false };
                input.Person.ApplyTo(trainer);
                trainers.Add(trainer);
                await trainers.SaveAsync();
                person = trainer;
            }
            else
            {
                var member = new Member { JoinDate = today };
                input.Person.ApplyTo(member);
                members.Add(member);
                await members.SaveAsync();
                person = member;
            }

            account = NewAccount(person);
            var created = await users.CreateAsync(account, input.Password);
            if (!created.Succeeded) return Fail(created, "Password");
            var role = await users.AddToRoleAsync(account, isTrainer ? "Trainer" : "Member");
            if (!role.Succeeded) return Fail(role);
            var pending = await users.AddClaimAsync(account, new Claim(CodeService.PendingClaim, "true"));
            if (!pending.Succeeded) return Fail(pending);
            return isTrainer ? await BlockAsync(account, true) : Result.Success;
        });

        if (result.Ok) await codes.SendAsync(account!, CodeService.Confirm);
        return result;
    }

    public async Task<Result> CompleteExternalAsync(ApplicationUser user, string name, string phone)
    {
        if (user.PersonId is not null || !await users.IsInRoleAsync(user, "Member")) return Result.NotFound;

        return await unit.InTransactionAsync(async () =>
        {
            var input = new PersonInput(name, user.Email!, phone);
            var check = await PersonRules.CheckAsync(people, input, 0);
            if (!check.Ok) return check;

            var member = new Member { JoinDate = DateOnly.FromDateTime(Gym.Application.AppClock.Today) };
            input.ApplyTo(member);
            members.Add(member);
            await members.SaveAsync();

            user.PersonId = member.Id;
            user.PhoneNumber = member.Phone;
            SetName(user, member.Name);
            var updated = await users.UpdateAsync(user);
            return updated.Succeeded ? Result.Success : Fail(updated);
        });
    }

    public async Task<Result> CreateForAsync(User person)
    {
        if (await users.FindByEmailAsync(person.Email) is not null)
            return new("This email is already used.", "Email");

        var account = NewAccount(person);
        var created = await users.CreateAsync(account);
        if (!created.Succeeded) return Fail(created, "Email");
        var role = await users.AddToRoleAsync(account, person is Trainer ? "Trainer" : "Member");
        return role.Succeeded ? Result.Success : Fail(role);
    }

    public async Task<Result> SyncAsync(User person)
    {
        var account = Find(person.Id);
        if (account is null) return Result.Success;

        var other = await users.FindByEmailAsync(person.Email);
        if (other is not null && other.Id != account.Id) return new("This email is already used.", "Email");

        await ForgetProofIfChangedAsync(account, person.Email);
        account.Email = account.UserName = person.Email;
        SetName(account, person.Name);
        account.PhoneNumber = person.Phone;
        var updated = await users.UpdateAsync(account);
        return updated.Succeeded ? Result.Success : Fail(updated, "Email");
    }

    public async Task<Result> DeleteForAsync(int personId)
    {
        var account = Find(personId);
        if (account is null) return Result.Success;
        var deleted = await users.DeleteAsync(account);
        return deleted.Succeeded ? Result.Success : Fail(deleted);
    }

    public Task<Result> SetBlockedAsync(int personId, bool blocked) =>
        Find(personId) is { } account ? BlockAsync(account, blocked) : Task.FromResult(Result.Success);

    public async Task<PasswordLink?> PasswordLinkAsync(int personId)
    {
        var account = Find(personId);
        if (account is null)
        {
            // Added before logins existed.
            User? person = await members.GetAsync(personId);
            person ??= await trainers.GetAsync(personId);
            if (person is null || !(await CreateForAsync(person)).Ok) return null;
            account = Find(personId)!;
            if (!person.IsActive) await BlockAsync(account, true);
        }
        return new(account.Id, await users.GeneratePasswordResetTokenAsync(account));
    }

    public async Task<Result> SetPasswordAsync(string userId, string token, string password)
    {
        var account = await users.FindByIdAsync(userId);
        if (account is null) return new("This link is not valid any more.");
        var reset = await users.ResetPasswordAsync(account, token, password);
        if (!reset.Succeeded) return Fail(reset, "Password");

        await ClearPendingAsync(account);
        // Lifts the short lock after wrong passwords, never a deactivation.
        if (account.LockoutEnd < DateTimeOffset.UtcNow.AddYears(1))
        {
            await users.SetLockoutEndDateAsync(account, null);
            await users.ResetAccessFailedCountAsync(account);
        }
        return Result.Success;
    }

    public async Task SendCodeAsync(string email, string purpose)
    {
        if (await users.FindByEmailAsync(email.Trim()) is not { } account) return;
        if (purpose == CodeService.Confirm && !await IsPendingAsync(account)) return;
        await codes.SendAsync(account, purpose);
    }

    public async Task<bool> ConfirmEmailAsync(string email, string code)
    {
        var account = await users.FindByEmailAsync(email.Trim());
        if (account is null || !await codes.CheckAsync(account, CodeService.Confirm, code)) return false;

        account.EmailConfirmed = true;
        await users.UpdateAsync(account);
        await ClearPendingAsync(account);
        // A new trainer is still locked until the admin activates the account.
        if (!await users.IsLockedOutAsync(account)) await signIn.SignInAsync(account, isPersistent: false);
        return true;
    }

    public async Task<PasswordLink?> VerifyResetCodeAsync(string email, string code)
    {
        var account = await users.FindByEmailAsync(email.Trim());
        if (account is null || !await codes.CheckAsync(account, CodeService.Reset, code)) return null;

        if (!account.EmailConfirmed)
        {
            if (await users.HasPasswordAsync(account)) await users.RemovePasswordAsync(account);
            account.EmailConfirmed = true;
            await users.UpdateAsync(account);
            await ClearPendingAsync(account);
        }
        return new(account.Id, await users.GeneratePasswordResetTokenAsync(account));
    }

    private async Task<bool> IsPendingAsync(ApplicationUser account) =>
        (await users.GetClaimsAsync(account)).Any(c => c.Type == CodeService.PendingClaim);

    private async Task ClearPendingAsync(ApplicationUser account)
    {
        var pending = (await users.GetClaimsAsync(account)).Where(c => c.Type == CodeService.PendingClaim).ToList();
        if (pending.Count > 0) await users.RemoveClaimsAsync(account, pending);
    }

    // A new email has not been proven, and old Google links belong to the old one.
    private async Task ForgetProofIfChangedAsync(ApplicationUser account, string email)
    {
        if (string.Equals(account.Email, email, StringComparison.OrdinalIgnoreCase)) return;
        account.EmailConfirmed = false;
        foreach (var login in await users.GetLoginsAsync(account))
            await users.RemoveLoginAsync(account, login.LoginProvider, login.ProviderKey);
    }

    public async Task<Result> UpdateAccountAsync(ApplicationUser user, string firstName, string lastName, string email, string? phone)
    {
        var other = await users.FindByEmailAsync(email.Trim());
        if (other is not null && other.Id != user.Id) return new("This email is already used.", "Email");

        await ForgetProofIfChangedAsync(user, email.Trim());
        user.FirstName = firstName.Trim();
        user.LastName = lastName.Trim();
        user.Email = user.UserName = email.Trim().ToLowerInvariant();
        user.PhoneNumber = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        var updated = await users.UpdateAsync(user);
        if (!updated.Succeeded) return Fail(updated, "Email");

        await signIn.RefreshSignInAsync(user);
        return Result.Success;
    }

    public async Task<Result> ChangePasswordAsync(ApplicationUser user, string current, string next)
    {
        var changed = await users.ChangePasswordAsync(user, current, next);
        if (!changed.Succeeded) return Fail(changed, "NewPassword");
        await signIn.RefreshSignInAsync(user);
        return Result.Success;
    }

    private ApplicationUser? Find(int personId) => users.Users.FirstOrDefault(u => u.PersonId == personId);

    private static ApplicationUser NewAccount(User person)
    {
        var account = new ApplicationUser
        {
            UserName = person.Email, Email = person.Email, PhoneNumber = person.Phone, PersonId = person.Id
        };
        SetName(account, person.Name);
        return account;
    }

    // Identity keeps first and last name; a member or trainer types one full name.
    private static void SetName(ApplicationUser account, string fullName)
    {
        var parts = fullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        account.FirstName = parts.Length > 0 ? parts[0] : null;
        account.LastName = parts.Length > 1 ? parts[1] : null;
    }

    // A new security stamp signs out any open session straight away.
    private async Task<Result> BlockAsync(ApplicationUser account, bool blocked)
    {
        await users.SetLockoutEnabledAsync(account, true);
        var set = await users.SetLockoutEndDateAsync(account, blocked ? DateTimeOffset.MaxValue : null);
        if (set.Succeeded && blocked)
        {
            // Deactivation also ends a temporary admin role.
            var until = (await users.GetClaimsAsync(account)).Where(c => c.Type == AdminAccess.UntilClaim).ToList();
            if (until.Count > 0)
            {
                await users.RemoveFromRoleAsync(account, "Admin");
                await users.RemoveClaimsAsync(account, until);
            }
            set = await users.UpdateSecurityStampAsync(account);
        }
        return set.Succeeded ? Result.Success : Fail(set);
    }

    private static Result Fail(IdentityResult result, string field = "") =>
        new(string.Join(" ", result.Errors.Select(e => e.Description)), field);
}
