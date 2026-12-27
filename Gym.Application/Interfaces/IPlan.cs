using Gym.Domain.Entities;

namespace Gym.Application.Interfaces;

public record PlanInput(string Name, string? Description, int DurationDays, decimal Price);

public interface IPlanRepository
{
    Task<List<Plan>> ListAsync();
    Task<Plan?> GetAsync(int id);
    Task<bool> HasRunningMembershipsAsync(int planId, DateTime utcNow);
    void Add(Plan plan);
    Task SaveAsync();
}

public interface IPlanService
{
    Task<List<Plan>> ListAsync();
    Task<Plan?> GetAsync(int id);
    Task<Result> CreateAsync(PlanInput input);
    Task<Result> UpdateAsync(int id, PlanInput input);
    Task<Result> ToggleAsync(int id);
}
