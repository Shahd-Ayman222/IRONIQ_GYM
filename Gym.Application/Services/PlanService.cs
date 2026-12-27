using Gym.Application.Interfaces;
using Gym.Domain.Entities;

namespace Gym.Application.Services;

public class PlanService(IPlanRepository plans) : IPlanService
{
    public Task<List<Plan>> ListAsync() => plans.ListAsync();
    public Task<Plan?> GetAsync(int id) => plans.GetAsync(id);

    public async Task<Result> CreateAsync(PlanInput input)
    {
        var plan = new Plan { IsActive = true };
        Apply(input, plan);
        plans.Add(plan);
        await plans.SaveAsync();
        return Result.Success;
    }

    public async Task<Result> UpdateAsync(int id, PlanInput input)
    {
        var plan = await plans.GetAsync(id);
        if (plan is null) return Result.NotFound;
        if (await InUseAsync(id)) return new("This plan has active memberships and cannot be changed.");
        Apply(input, plan);
        await plans.SaveAsync();
        return Result.Success;
    }

    public async Task<Result> ToggleAsync(int id)
    {
        var plan = await plans.GetAsync(id);
        if (plan is null) return Result.NotFound;
        if (plan.IsActive && await InUseAsync(id))
            return new("This plan has active memberships and cannot be deactivated.");
        plan.IsActive = !plan.IsActive;
        await plans.SaveAsync();
        return Result.Success;
    }

    private Task<bool> InUseAsync(int id) => plans.HasRunningMembershipsAsync(id, DateTime.UtcNow);

    private static void Apply(PlanInput input, Plan plan)
    {
        plan.Name = input.Name.Trim();
        plan.Description = input.Description?.Trim();
        plan.DurationDays = input.DurationDays;
        plan.Price = input.Price;
    }
}
