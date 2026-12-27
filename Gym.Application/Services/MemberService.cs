using Gym.Application.Interfaces;
using Gym.Domain.Entities;

namespace Gym.Application.Services;

public class MemberService(IMemberRepository members, IPersonRepository people,
                           IAccountService accounts, IUnitOfWork unit,
                           IMembershipRepository memberships,
                           IBookingRepository bookings) : IMemberService
{
    public Task<List<Member>> ListAsync() => members.ListAsync();
    public Task<Member?> GetAsync(int id) => members.GetAsync(id);

    public async Task<Result> SetPhotoAsync(int id, string? path)
    {
        var member = await members.GetAsync(id);
        if (member is null) return Result.NotFound;
        member.PhotoPath = path;
        await members.SaveAsync();
        return Result.Success;
    }

    // Signs the person in with an account, so this also creates / updates the login (see AccountService).
    public Task<Result> CreateAsync(PersonInput input) =>
        unit.InTransactionAsync(async () =>
        {
            var check = await PersonRules.CheckAsync(people, input, 0);
            if (!check.Ok) return check;

            var member = new Member { JoinDate = DateOnly.FromDateTime(Gym.Application.AppClock.Today) };
            input.ApplyTo(member);
            members.Add(member);
            await members.SaveAsync();
            return await accounts.CreateForAsync(member);
        });

    public Task<Result> UpdateAsync(int id, PersonInput input) =>
        unit.InTransactionAsync(async () =>
        {
            var member = await members.GetAsync(id);
            if (member is null) return Result.NotFound;

            var check = await PersonRules.CheckAsync(people, input, id);
            if (!check.Ok) return check;

            input.ApplyTo(member);
            await members.SaveAsync();
            return await accounts.SyncAsync(member);
        });

    public async Task<Result> SaveProfileAsync(int id, string name, string phone, MemberProfile profile)
    {
        var member = await members.GetAsync(id);
        if (member is null) return Result.NotFound;

        var input = new PersonInput(name, member.Email, phone);
        var check = await PersonRules.CheckAsync(people, input, id);
        if (!check.Ok) return check;
        check = profile.Details.Validate();
        if (!check.Ok) return check;

        input.ApplyTo(member);
        profile.Details.ApplyTo(member);
        if (profile.PhotoPath is not null) member.PhotoPath = profile.PhotoPath;
        // The login keeps its own copy of the name and phone.
        return await unit.InTransactionAsync(async () =>
        {
            await members.SaveAsync();
            return await accounts.SyncAsync(member);
        });
    }

    // A member who leaves keeps the history but cannot sign in. Nothing is refunded.
    public async Task<Result> SetActiveAsync(int id, bool active)
    {
        var member = await members.GetAsync(id);
        if (member is null) return Result.NotFound;

        return await unit.InTransactionAsync(async () =>
        {
            member.IsActive = active;
            if (!active)
            {
                var utcNow = DateTime.UtcNow;
                foreach (var m in member.Memberships.Where(m => m.EndDate > utcNow).ToList())
                {
                    // Running: ends now. Not started yet: removed.
                    if (m.StartDate < utcNow) m.EndDate = utcNow;
                    else memberships.Remove(m);
                }
                foreach (var b in member.Bookings.Where(b => b.Session.StartDate > Gym.Application.AppClock.Now).ToList())
                    bookings.Remove(b);
            }
            await members.SaveAsync();
            return await accounts.SetBlockedAsync(id, !active);
        });
    }

    // Only a member added by mistake can be deleted; history is never lost.
    public async Task<Result> DeleteAsync(int id)
    {
        var member = await members.GetAsync(id);
        if (member is null) return Result.NotFound;
        if (member.Memberships.Count > 0 || member.Bookings.Count > 0)
            return new("This member has memberships or bookings and cannot be deleted.");

        return await unit.InTransactionAsync(async () =>
        {
            var removed = await accounts.DeleteForAsync(id);
            if (!removed.Ok) return removed;
            members.Remove(member);
            await members.SaveAsync();
            return Result.Success;
        });
    }
}
