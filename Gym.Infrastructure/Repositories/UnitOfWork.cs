using Gym.Application;
using Gym.Application.Interfaces;
using Gym.Infrastructure.Data;

namespace Gym.Infrastructure.Repositories;

public class UnitOfWork(GymDbContext db) : IUnitOfWork
{
    // The person and the login are saved together or not at all.
    public async Task<Result> InTransactionAsync(Func<Task<Result>> work)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var result = await work();
        if (result.Ok) await tx.CommitAsync();
        return result;
    }
}
