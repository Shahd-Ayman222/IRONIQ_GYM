using System.Data;
using Gym.Application.Interfaces;
using Gym.Domain.Entities;
using Gym.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Gym.Infrastructure.Repositories;

public class BookingRepository(GymDbContext db) : IBookingRepository
{
    public Task<List<Booking>> ListAsync() =>
        db.Bookings.Include(b => b.Member)
            .Include(b => b.Session).ThenInclude(s => s.Trainer)
            .OrderByDescending(b => b.Session.StartDate).ToListAsync();

    public Task<Booking?> GetAsync(int id) =>
        db.Bookings.Include(b => b.Session).FirstOrDefaultAsync(b => b.Id == id);

    public async Task<bool> TryAddAsync(Booking booking, int capacity)
    {
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        if (await db.Bookings.CountAsync(b => b.SessionId == booking.SessionId) >= capacity) return false;

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return true;
    }

    public void Remove(Booking booking) => db.Bookings.Remove(booking);
    public Task SaveAsync() => db.SaveChangesAsync();
}
