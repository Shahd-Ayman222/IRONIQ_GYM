namespace Gym.Application.Interfaces;

public interface IUnitOfWork
{
    // Commits only when the work succeeds.
    Task<Result> InTransactionAsync(Func<Task<Result>> work);
}
