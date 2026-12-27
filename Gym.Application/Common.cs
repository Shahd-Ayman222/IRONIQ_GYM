using System.Text.RegularExpressions;
using Gym.Domain.Entities;

namespace Gym.Application;

public record Result(string? Error = null, string Field = "")
{
    public bool Ok => Error is null;
    public static readonly Result Success = new();
    public static readonly Result NotFound = new("Record not found.");
}

public static class MembershipStatus
{
    public const string Active = "Active", Pending = "Pending", Expired = "Expired", Inactive = "Inactive",
        Deactivated = "Deactivated";

    public static string Of(Membership m, DateTime utcNow) =>
        m.EndDate <= utcNow ? Expired : m.StartDate > utcNow ? Pending : Active;

    public static string Of(Member member, DateTime utcNow)
    {
        if (!member.IsActive) return Deactivated;
        var all = member.Memberships.Select(m => Of(m, utcNow)).ToList();
        if (all.Contains(Active)) return Active;
        if (all.Contains(Pending)) return Pending;
        return all.Count > 0 ? Expired : Inactive;
    }
}

// Shared by the forms (client + server) and the services.
public static class Rules
{
    public const string Name = @"^\s*[A-Za-z\u0621-\u0652]+(?: +[A-Za-z\u0621-\u0652]+)*\s*$";
    public const string NameMessage = "Use letters and spaces only.";
    public const string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
    public const string Phone = "^01[0125][0-9]{8}$";
    public const int MinAge = 10, MaxAge = 100;

    public static bool BirthDateOk(DateOnly date)
    {
        var today = DateOnly.FromDateTime(Gym.Application.AppClock.Today);
        return date <= today.AddYears(-MinAge) && date >= today.AddYears(-MaxAge);
    }
}

// What the admin (or a new sign-up) has to type.
public record PersonInput(string Name, string Email, string Phone,
    DateOnly? DateOfBirth = null, Gym.Domain.Enums.Gender? Gender = null, string? PhotoPath = null)
{
    public Result Validate()
    {
        var name = Name?.Trim() ?? "";
        if (name.Length is < 3 or > 50 || !Regex.IsMatch(name, Rules.Name))
            return new("Enter a valid name (3 to 50 letters).", "Name");
        if (!Regex.IsMatch(Phone.Trim(), Rules.Phone))
            return new("Enter a valid Egyptian mobile number (11 digits).", "Phone");
        if (!Regex.IsMatch(Email.Trim(), Rules.Email))
            return new("Enter a valid email address.", "Email");
        if (DateOfBirth is { } birth && !Rules.BirthDateOk(birth))
            return new("Enter a valid date of birth.", "DateOfBirth");
        return Result.Success;
    }

    public void ApplyTo(User user)
    {
        user.Name = Name.Trim();
        user.Email = Email.Trim().ToLowerInvariant();
        user.Phone = Phone.Trim();
        // Empty means "not on this form": keep what is stored.
        if (DateOfBirth is not null) user.DateOfBirth = DateOfBirth;
        if (Gender is not null) user.Gender = Gender;
        if (PhotoPath is not null && user is Member member) member.PhotoPath = PhotoPath;
    }
}

// Filled in by the member or trainer. The address is optional.
public record PersonDetails(DateOnly DateOfBirth, Gym.Domain.Enums.Gender Gender,
    int? BuildingNumber, string? Street, string? City)
{
    public Result Validate()
    {
        if (!Rules.BirthDateOk(DateOfBirth))
            return new("Enter a valid date of birth.", "DateOfBirth");
        var parts = new[] { BuildingNumber is not null, !string.IsNullOrWhiteSpace(Street), !string.IsNullOrWhiteSpace(City) };
        if (parts.Any(x => x) && !parts.All(x => x))
            return new("Fill in the whole address or leave it empty.", "City");
        return Result.Success;
    }

    public void ApplyTo(User user)
    {
        user.DateOfBirth = DateOfBirth;
        user.Gender = Gender;
        // The address is no longer on screen, so an empty one must not erase a stored one.
        if (BuildingNumber is not null) user.Address = new Address { BuildingNumber = BuildingNumber.Value, Street = Street!.Trim(), City = City!.Trim() };
    }
}
