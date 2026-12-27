using Gym.Domain.Entities;

namespace Gym.Application.Interfaces;

public record SessionInput(string Description, int Capacity, DateTime StartDate, DateTime EndDate,
    int TrainerId, Gym.Domain.Enums.Hall Hall);

public interface ISessionRepository
{
    Task<List<TrainingSession>> ListAsync();
    Task<TrainingSession?> GetAsync(int id);
    Task<List<Category>> CategoriesAsync();
    Task<bool> TrainerBusyAsync(int trainerId, DateTime start, DateTime end, int exceptId);
    Task<bool> HallBusyAsync(Gym.Domain.Enums.Hall hall, DateTime start, DateTime end, int exceptId);
    // The category with this name, created when it does not exist yet.
    Task<Category> CategoryAsync(string name);
    void Add(TrainingSession session);
    void Remove(TrainingSession session);
    Task SaveAsync();
}

public interface ISessionService
{
    Task<List<TrainingSession>> ListAsync();
    Task<TrainingSession?> GetAsync(int id);
    Task<List<Category>> CategoriesAsync();
    Task<Result> CreateAsync(SessionInput input);
    Task<Result> UpdateAsync(int id, SessionInput input);
    Task<Result> DeleteAsync(int id);
}
