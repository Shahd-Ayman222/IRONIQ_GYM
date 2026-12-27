using Gym.Application.Interfaces;
using Gym.Domain.Entities;

namespace Gym.Application.Services;

public class TrainerService(ITrainerRepository trainers, IPersonRepository people,
                            IAccountService accounts, IUnitOfWork unit) : ITrainerService
{
    public Task<List<Trainer>> ListAsync() => trainers.ListAsync();
    public Task<Trainer?> GetAsync(int id) => trainers.GetAsync(id);

    public async Task<Result> SetPhotoAsync(int id, string? path)
    {
        var trainer = await trainers.GetAsync(id);
        if (trainer is null) return Result.NotFound;
        trainer.PhotoPath = path;
        await trainers.SaveAsync();
        return Result.Success;
    }

    public Task<Result> CreateAsync(TrainerInput input) =>
        unit.InTransactionAsync(async () =>
        {
            var check = await PersonRules.CheckAsync(people, input.Person, 0);
            if (!check.Ok) return check;

            var trainer = new Trainer { HireDate = DateOnly.FromDateTime(Gym.Application.AppClock.Today), Specialty = input.Specialty };
            input.Person.ApplyTo(trainer);
            trainers.Add(trainer);
            await trainers.SaveAsync();
            return await accounts.CreateForAsync(trainer);
        });

    public Task<Result> UpdateAsync(int id, TrainerInput input) =>
        unit.InTransactionAsync(async () =>
        {
            var trainer = await trainers.GetAsync(id);
            if (trainer is null) return Result.NotFound;

            var check = await PersonRules.CheckAsync(people, input.Person, id);
            if (!check.Ok) return check;

            input.Person.ApplyTo(trainer);
            trainer.Specialty = input.Specialty;
            await trainers.SaveAsync();
            return await accounts.SyncAsync(trainer);
        });

    public async Task<Result> SaveProfileAsync(int id, string name, string phone, TrainerProfile profile)
    {
        var trainer = await trainers.GetAsync(id);
        if (trainer is null) return Result.NotFound;

        var input = new PersonInput(name, trainer.Email, phone);
        var check = await PersonRules.CheckAsync(people, input, id);
        if (!check.Ok) return check;
        check = profile.Details.Validate();
        if (!check.Ok) return check;

        input.ApplyTo(trainer);
        profile.Details.ApplyTo(trainer);
        trainer.Specialty = profile.Specialty;
        if (profile.PhotoPath is not null) trainer.PhotoPath = profile.PhotoPath;
        // The login keeps its own copy of the name and phone.
        return await unit.InTransactionAsync(async () =>
        {
            await trainers.SaveAsync();
            return await accounts.SyncAsync(trainer);
        });
    }

    public async Task<Result> SetActiveAsync(int id, bool active)
    {
        var trainer = await trainers.GetAsync(id);
        if (trainer is null) return Result.NotFound;
        if (!active && trainer.Sessions.Any(s => s.EndDate > Gym.Application.AppClock.Now))
            return new("Move or delete this trainer's upcoming sessions first.");

        return await unit.InTransactionAsync(async () =>
        {
            trainer.IsActive = active;
            await trainers.SaveAsync();
            return await accounts.SetBlockedAsync(id, !active);
        });
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var trainer = await trainers.GetAsync(id);
        if (trainer is null) return Result.NotFound;
        if (trainer.Sessions.Count > 0) return new("This trainer has sessions and cannot be deleted. Deactivate instead.");

        return await unit.InTransactionAsync(async () =>
        {
            var removed = await accounts.DeleteForAsync(id);
            if (!removed.Ok) return removed;
            trainers.Remove(trainer);
            await trainers.SaveAsync();
            return Result.Success;
        });
    }
}
