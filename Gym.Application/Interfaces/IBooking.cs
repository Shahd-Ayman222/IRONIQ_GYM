using Gym.Domain.Entities;

namespace Gym.Application.Interfaces;

public interface IBookingRepository
{
    Task<List<Booking>> ListAsync();
    Task<Booking?> GetAsync(int id);
    // Checks capacity and saves in one transaction; false when the session is full.
    Task<bool> TryAddAsync(Booking booking, int capacity);
    void Remove(Booking booking);
    Task SaveAsync();
}

public interface IBookingService
{
    Task<List<Booking>> ListAsync();
    Task<Result> BookAsync(int memberId, int sessionId);
    Task<Result> AttendAsync(int id);
    Task<Result> CancelAsync(int id);
    Task<Result> RateAsync(int memberId, int bookingId, int stars, string? comment);
    Task<Result> RemoveCommentAsync(int id);
    Task<Result> CheckInAsync(int memberId, int sessionId);
}
