using Gym.Domain.Entities;
using Gym.Domain.Enums;

namespace Gym.Application.Interfaces;

public record TrainerInput(PersonInput Person, TrainerSpecialty Specialty);
public record TrainerProfile(PersonDetails Details, TrainerSpecialty Specialty, string? PhotoPath = null);

public interface ITrainerRepository
{
    Task<List<Trainer>> ListAsync();
    Task<Trainer?> GetAsync(int id);
    void Add(Trainer trainer);
    void Remove(Trainer trainer);
    Task SaveAsync();
}

public interface ITrainerService
{
    Task<Result> SetPhotoAsync(int id, string? path);
    Task<List<Trainer>> ListAsync();
    Task<Trainer?> GetAsync(int id);
    Task<Result> CreateAsync(TrainerInput input);
    Task<Result> UpdateAsync(int id, TrainerInput input);
    Task<Result> SaveProfileAsync(int id, string name, string phone, TrainerProfile profile);
    Task<Result> SetActiveAsync(int id, bool active);
    Task<Result> DeleteAsync(int id);
}
