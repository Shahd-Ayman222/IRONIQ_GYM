using Gym.Application.Interfaces;
using Gym.Domain.Entities;
using Gym.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Gym.Infrastructure.Repositories;

public class PlanRepository(GymDbContext db) : IPlanRepository
{
    public Task<List<Plan>> ListAsync() =>
        db.Plans.Include(p => p.Memberships).OrderBy(p => p.DurationDays).ToListAsync();

    public Task<bool> HasRunningMembershipsAsync(int planId, DateTime utcNow) =>
        db.Memberships.AnyAsync(m => m.PlanId == planId && m.EndDate > utcNow);
    public Task<Plan?> GetAsync(int id) => db.Plans.FirstOrDefaultAsync(p => p.Id == id);
    public void Add(Plan plan) => db.Plans.Add(plan);
    public Task SaveAsync() => db.SaveChangesAsync();
}
