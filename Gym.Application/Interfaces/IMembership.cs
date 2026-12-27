using Gym.Domain.Entities;

namespace Gym.Application.Interfaces;

public interface IMembershipRepository
{
    Task<List<Membership>> ListAsync();
    Task<Membership?> GetAsync(int id);
    Task<bool> OverlapsAsync(int memberId, DateTime start, DateTime end);
    void Add(Membership membership);
    void Remove(Membership membership);
    Task SaveAsync();
}

public interface IMembershipService
{
    Task<List<Membership>> ListAsync();
    Task<Result> AssignAsync(int memberId, int planId, DateOnly startDate);
    Task<Result> CancelAsync(int id);
}
