namespace Gym.Application.Interfaces;

// Members and trainers share the Users table, so email and phone are unique across both.
public interface IPersonRepository
{
    Task<bool> EmailTakenAsync(string email, int exceptId);
    Task<bool> PhoneTakenAsync(string phone, int exceptId);
}
