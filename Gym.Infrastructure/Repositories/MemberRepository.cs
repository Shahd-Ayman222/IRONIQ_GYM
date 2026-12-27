using Gym.Application.Interfaces;
using Gym.Domain.Entities;
using Gym.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Gym.Infrastructure.Repositories;

public class MemberRepository(GymDbContext db) : IMemberRepository
{
    public Task<List<Member>> ListAsync() =>
        db.Members.Include(m => m.Memberships).Include(m => m.HealthRecord)
            .Include(m => m.Bookings).ThenInclude(b => b.Session)
            .AsSplitQuery()
            .OrderByDescending(m => m.Id).ToListAsync();

    // IgnoreQueryFilters keeps memberships of soft-deleted plans in the history.
    public Task<Member?> GetAsync(int id) =>
        db.Members.IgnoreQueryFilters()
            .Include(m => m.HealthRecord)
            .Include(m => m.Memberships).ThenInclude(x => x.Plan)
            .Include(m => m.Bookings).ThenInclude(b => b.Session)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.Id == id);

    public void Add(Member member) => db.Members.Add(member);
    public void Remove(Member member) => db.Members.Remove(member);
    public Task SaveAsync() => db.SaveChangesAsync();
}
