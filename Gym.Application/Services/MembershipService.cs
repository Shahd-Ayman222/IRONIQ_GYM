using Gym.Application.Interfaces;
using Gym.Domain.Entities;

namespace Gym.Application.Services;

public class MembershipService(IMembershipRepository memberships,
                               IMemberRepository members,
                               IPlanRepository plans) : IMembershipService
{
    public Task<List<Membership>> ListAsync() => memberships.ListAsync();

    public async Task<Result> AssignAsync(int memberId, int planId, DateOnly startDate)
    {
        var member = await members.GetAsync(memberId);
        if (member is null) return new("Select a member.", "MemberId");
        if (!member.IsActive) return new("This member is deactivated.", "MemberId");

        var plan = await plans.GetAsync(planId);
        if (plan is null || !plan.IsActive) return new("Select an active plan.", "PlanId");

        var today = DateOnly.FromDateTime(Gym.Application.AppClock.Today);
        if (startDate < today) return new("Start date cannot be in the past.", "StartDate");

        // Stored in UTC, like the database default.
        var start = startDate == today
            ? DateTime.UtcNow
            : Gym.Application.AppClock.ToUtc(startDate.ToDateTime(TimeOnly.MinValue));
        var end = start.AddDays(plan.DurationDays);

        if (await memberships.OverlapsAsync(memberId, start, end))
            return new("This member already has a membership in this period.", "MemberId");

        memberships.Add(new Membership { MemberId = memberId, PlanId = planId, StartDate = start, EndDate = end });
        await memberships.SaveAsync();
        return Result.Success;
    }

    public async Task<Result> CancelAsync(int id)
    {
        var membership = await memberships.GetAsync(id);
        if (membership is null) return Result.NotFound;

        var now = DateTime.UtcNow;
        if (membership.EndDate <= now) return new("This membership has already ended.");

        // Not started yet: remove it. Already running: end it now and keep the history.
        if (membership.StartDate >= now) memberships.Remove(membership);
        else membership.EndDate = now;

        await memberships.SaveAsync();
        return Result.Success;
    }
}
