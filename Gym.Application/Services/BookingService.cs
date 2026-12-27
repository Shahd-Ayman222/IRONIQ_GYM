using Gym.Application.Interfaces;
using Gym.Domain.Entities;

namespace Gym.Application.Services;

public class BookingService(IBookingRepository bookings,
                            IMemberRepository members,
                            ISessionRepository sessions) : IBookingService
{
    public Task<List<Booking>> ListAsync() => bookings.ListAsync();

    public async Task<Result> BookAsync(int memberId, int sessionId)
    {
        var member = await members.GetAsync(memberId);
        if (member is null) return new("Select a member.", "MemberId");
        if (!member.IsActive) return new("This member is deactivated.", "MemberId");

        var session = await sessions.GetAsync(sessionId);
        if (session is null || session.StartDate <= Gym.Application.AppClock.Now)
            return new("Select an upcoming session.", "SessionId");

        // Sessions are stored in local time, memberships in UTC.
        var startUtc = AppClock.ToUtc(session.StartDate);
        var now = DateTime.UtcNow;
        var covered = member.Memberships.Any(m =>
            m.EndDate > now && m.StartDate <= startUtc && m.EndDate > startUtc);
        if (!covered) return new("The member has no active membership on the session date.", "MemberId");

        if (session.Bookings.Any(b => b.MemberId == memberId))
            return new("The member has already booked this session.", "SessionId");
        if (member.Bookings.Any(b => b.Session.StartDate < session.EndDate && b.Session.EndDate > session.StartDate))
            return new("The member has another session at this time.", "SessionId");

        var booking = new Booking { MemberId = memberId, SessionId = sessionId, BookingDate = now };
        if (!await bookings.TryAddAsync(booking, session.Capacity))
            return new("This session is full.", "SessionId");
        return Result.Success;
    }

    public async Task<Result> AttendAsync(int id)
    {
        var booking = await bookings.GetAsync(id);
        if (booking is null) return Result.NotFound;
        if (booking.Session.StartDate > Gym.Application.AppClock.Now)
            return new("Attendance can be marked after the session starts.");

        booking.IsAttended = true;
        await bookings.SaveAsync();
        return Result.Success;
    }

    public async Task<Result> RateAsync(int memberId, int bookingId, int stars, string? comment)
    {
        var booking = await bookings.GetAsync(bookingId);
        if (booking is null || booking.MemberId != memberId) return Result.NotFound;
        if (!booking.IsAttended || booking.Session.EndDate > Gym.Application.AppClock.Now)
            return new("You can rate only a session you attended, after it ends.");
        if (stars is < 1 or > 5) return new("Choose from 1 to 5 stars.");
        comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
        if (comment?.Length > 300) return new("The comment is too long (300 characters).");

        booking.Rating = stars;
        booking.Comment = comment;
        await bookings.SaveAsync();
        return Result.Success;
    }

    public async Task<Result> RemoveCommentAsync(int id)
    {
        var booking = await bookings.GetAsync(id);
        if (booking is null) return Result.NotFound;
        booking.Comment = null;
        await bookings.SaveAsync();
        return Result.Success;
    }

    // QR check-in: any member with a booking for this session.
    public async Task<Result> CheckInAsync(int memberId, int sessionId)
    {
        var booking = (await bookings.ListAsync())
            .FirstOrDefault(b => b.MemberId == memberId && b.SessionId == sessionId);
        if (booking is null) return new("You have no booking for this session.");

        booking.IsAttended = true;
        await bookings.SaveAsync();
        return Result.Success;
    }

    public async Task<Result> CancelAsync(int id)
    {
        var booking = await bookings.GetAsync(id);
        if (booking is null) return Result.NotFound;
        if (booking.Session.StartDate <= Gym.Application.AppClock.Now)
            return new("A booking cannot be cancelled after the session starts.");

        bookings.Remove(booking);
        await bookings.SaveAsync();
        return Result.Success;
    }
}
