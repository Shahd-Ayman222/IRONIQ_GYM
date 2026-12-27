using Gym.Application.Interfaces;
using Gym.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Gym.Infrastructure.Repositories;

public class PersonRepository(GymDbContext db) : IPersonRepository
{
    public Task<bool> EmailTakenAsync(string email, int exceptId) =>
        db.GymUsers.AnyAsync(u => u.Email == email && u.Id != exceptId);

    public Task<bool> PhoneTakenAsync(string phone, int exceptId) =>
        db.GymUsers.AnyAsync(u => u.Phone == phone && u.Id != exceptId);
}
