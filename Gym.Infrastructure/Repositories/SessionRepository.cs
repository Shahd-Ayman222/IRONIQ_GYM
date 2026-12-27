using Gym.Application.Interfaces;
using Gym.Domain.Entities;
using Gym.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Gym.Infrastructure.Repositories;

public class SessionRepository(GymDbContext db) : ISessionRepository
{
    public Task<List<TrainingSession>> ListAsync() =>
        db.Sessions.Include(s => s.Trainer).Include(s => s.Category).Include(s => s.Bookings)
            .OrderByDescending(s => s.StartDate).ToListAsync();

    public Task<TrainingSession?> GetAsync(int id) =>
        db.Sessions.Include(s => s.Bookings).FirstOrDefaultAsync(s => s.Id == id);

    public Task<List<Category>> CategoriesAsync() => db.Categories.OrderBy(c => c.Name).ToListAsync();

    public Task<bool> TrainerBusyAsync(int trainerId, DateTime start, DateTime end, int exceptId) =>
        db.Sessions.AnyAsync(s => s.TrainerId == trainerId && s.Id != exceptId
                                  && s.StartDate < end && s.EndDate > start);

    public Task<bool> HallBusyAsync(Gym.Domain.Enums.Hall hall, DateTime start, DateTime end, int exceptId) =>
        db.Sessions.AnyAsync(s => s.Hall == hall && s.Id != exceptId && s.StartDate < end && s.EndDate > start);

    public async Task<Category> CategoryAsync(string name) =>
        await db.Categories.FirstOrDefaultAsync(c => c.Name == name) ?? new Category { Name = name };

    public void Add(TrainingSession session) => db.Sessions.Add(session);
    public void Remove(TrainingSession session) => db.Sessions.Remove(session);
    public Task SaveAsync() => db.SaveChangesAsync();
}
