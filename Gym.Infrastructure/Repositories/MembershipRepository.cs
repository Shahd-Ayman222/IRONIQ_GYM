using Gym.Application.Interfaces;
using Gym.Domain.Entities;
using Gym.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Gym.Infrastructure.Repositories;

public class MembershipRepository(GymDbContext db) : IMembershipRepository
{
    public Task<List<Membership>> ListAsync() =>
        db.Memberships.IgnoreQueryFilters()
            .Include(m => m.Member).Include(m => m.Plan)
            .OrderByDescending(m => m.StartDate).ToListAsync();

    public Task<Membership?> GetAsync(int id) => db.Memberships.FirstOrDefaultAsync(m => m.Id == id);

    public Task<bool> OverlapsAsync(int memberId, DateTime start, DateTime end) =>
        db.Memberships.AnyAsync(m => m.MemberId == memberId && m.StartDate < end && m.EndDate > start);

    public void Add(Membership membership) => db.Memberships.Add(membership);
    public void Remove(Membership membership) => db.Memberships.Remove(membership);
    public Task SaveAsync() => db.SaveChangesAsync();
}
