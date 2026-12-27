using Gym.Application.Interfaces;
using Gym.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Gym.Infrastructure.Repositories;

public class DashboardRepository(GymDbContext db) : IDashboardRepository
{
    public async Task<DashboardStats> GetStatsAsync()
    {
        var now = DateTime.UtcNow;
        var today = Gym.Application.AppClock.Today;
        var tomorrow = today.AddDays(1);
        var localNow = Gym.Application.AppClock.Now;

        var upcoming = await db.Sessions
            .Include(s => s.Trainer).Include(s => s.Bookings)
            .Where(s => s.StartDate >= localNow)
            .OrderBy(s => s.StartDate).Take(3).ToListAsync();

        var recent = await db.Members.Where(m => m.IsActive)
            .Include(m => m.Memberships)
            .OrderByDescending(m => m.JoinDate).ThenByDescending(m => m.Id).Take(3).ToListAsync();

        var firstMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-5);
        var starts = await db.Memberships
            .Where(m => m.StartDate >= firstMonth && m.StartDate <= now)
            .Select(m => m.StartDate).ToListAsync();
        var growth = Enumerable.Range(0, 6)
            .Select(i => firstMonth.AddMonths(i))
            .Select(month => new MonthCount(month,
                starts.Count(d => d.Year == month.Year && d.Month == month.Month)))
            .ToList();

        return new DashboardStats(
            await db.Members.CountAsync(m => m.IsActive),
            await db.Memberships.CountAsync(m => m.StartDate <= now && m.EndDate > now),
            await db.Trainers.CountAsync(t => t.IsActive),
            await db.Trainers.CountAsync(t => !t.IsActive),
            await db.Sessions.CountAsync(s => s.StartDate >= today && s.StartDate < tomorrow),
            upcoming.Select(s => new UpcomingSession(s.Description, s.StartDate, s.Trainer.Name,
                s.Bookings.Count, s.Capacity)).ToList(),
            recent.Select(m => new RecentMember(m.Id, m.Name, m.JoinDate,
                m.Memberships.Any(x => x.StartDate <= now && x.EndDate > now))).ToList(),
            growth);
    }
}
