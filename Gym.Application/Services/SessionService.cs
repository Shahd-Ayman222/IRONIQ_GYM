using Gym.Application.Interfaces;
using Gym.Domain.Entities;

namespace Gym.Application.Services;

public class SessionService(ISessionRepository sessions, ITrainerRepository trainers) : ISessionService
{
    public Task<List<TrainingSession>> ListAsync() => sessions.ListAsync();
    public Task<TrainingSession?> GetAsync(int id) => sessions.GetAsync(id);
    public Task<List<Category>> CategoriesAsync() => sessions.CategoriesAsync();

    public async Task<Result> CreateAsync(SessionInput input)
    {
        if (input.StartDate <= Gym.Application.AppClock.Now) return new("Start time must be in the future.", "StartDate");
        var check = await CheckAsync(input, 0);
        if (!check.Ok) return check;

        var session = new TrainingSession();
        Apply(input, session);
        await SetCategoryAsync(session);
        sessions.Add(session);
        await sessions.SaveAsync();
        return Result.Success;
    }

    public async Task<Result> UpdateAsync(int id, SessionInput input)
    {
        var session = await sessions.GetAsync(id);
        if (session is null) return Result.NotFound;
        if (session.EndDate <= Gym.Application.AppClock.Now) return new("A finished session cannot be edited.");

        var timeChanged = !SameMinute(input.StartDate, session.StartDate) || !SameMinute(input.EndDate, session.EndDate);
        if (timeChanged && session.Bookings.Count > 0)
            return new("Cancel the bookings before changing the session time.", "StartDate");
        if (!SameMinute(input.StartDate, session.StartDate) && input.StartDate <= Gym.Application.AppClock.Now)
            return new("Start time must be in the future.", "StartDate");
        if (input.Capacity < session.Bookings.Count)
            return new("Capacity cannot be less than the current bookings.", "Capacity");

        var check = await CheckAsync(input, id);
        if (!check.Ok) return check;

        Apply(input, session);
        await SetCategoryAsync(session);
        await sessions.SaveAsync();
        return Result.Success;
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var session = await sessions.GetAsync(id);
        if (session is null) return Result.NotFound;
        if (session.Bookings.Count > 0) return new("This session has bookings and cannot be deleted.");

        sessions.Remove(session);
        await sessions.SaveAsync();
        return Result.Success;
    }

    private async Task<Result> CheckAsync(SessionInput input, int id)
    {
        if (input.EndDate <= input.StartDate) return new("End time must be after start time.", "EndDate");
        if (input.Capacity is < 1 or > 25) return new("Capacity must be between 1 and 25.", "Capacity");
        if (await trainers.GetAsync(input.TrainerId) is not { IsActive: true })
            return new("Select an active trainer.", "TrainerId");
        if (await sessions.TrainerBusyAsync(input.TrainerId, input.StartDate, input.EndDate, id))
            return new("This trainer has another session at this time.", "TrainerId");
        if (await sessions.HallBusyAsync(input.Hall, input.StartDate, input.EndDate, id))
            return new("This hall is taken at this time.", "Hall");
        return Result.Success;
    }

    // A session's category is always its trainer's specialty.
    private async Task SetCategoryAsync(TrainingSession session)
    {
        var specialty = (await trainers.GetAsync(session.TrainerId))!.Specialty;
        var name = specialty == Gym.Domain.Enums.TrainerSpecialty.CrossFit ? "CrossFit"
            : System.Text.RegularExpressions.Regex.Replace(specialty.ToString(), "(?<=[a-z])(?=[A-Z])", " ");
        var category = await sessions.CategoryAsync(name);
        session.Category = category;
        if (category.Id != 0) session.CategoryId = category.Id;
    }

    // The datetime input has no seconds.
    private static bool SameMinute(DateTime a, DateTime b) => Math.Abs((a - b).TotalMinutes) < 1;

    private static void Apply(SessionInput input, TrainingSession session)
    {
        session.Description = input.Description.Trim();
        session.Capacity = input.Capacity;
        session.StartDate = input.StartDate;
        session.EndDate = input.EndDate;
        session.TrainerId = input.TrainerId;
        session.Hall = input.Hall;
    }
}
