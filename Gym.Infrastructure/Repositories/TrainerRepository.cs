using Gym.Application.Interfaces;
using Gym.Domain.Entities;
using Gym.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Gym.Infrastructure.Repositories;

public class TrainerRepository(GymDbContext db) : ITrainerRepository
{
    public Task<List<Trainer>> ListAsync() => db.Trainers.OrderBy(t => t.Name).ToListAsync();

    public Task<Trainer?> GetAsync(int id) =>
        db.Trainers.Include(t => t.Sessions).FirstOrDefaultAsync(t => t.Id == id);

    public void Add(Trainer trainer) => db.Trainers.Add(trainer);
    public void Remove(Trainer trainer) => db.Trainers.Remove(trainer);
    public Task SaveAsync() => db.SaveChangesAsync();
}
