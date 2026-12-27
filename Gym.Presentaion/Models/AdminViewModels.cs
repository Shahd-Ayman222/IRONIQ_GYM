using System.ComponentModel.DataAnnotations;
using Gym.Application.Interfaces;
using Gym.Application;
using Gym.Domain.Entities;
using Gym.Domain.Enums;

namespace Gym.Presentaion.Models;

public abstract class PersonForm
{
    public int Id { get; set; }

    [Required, StringLength(50, MinimumLength = 3), RegularExpression(Rules.Name, ErrorMessage = Rules.NameMessage), Display(Name = "Full name")]
    public string Name { get; set; } = "";

    [Required, EmailAddress, RegularExpression(EmailRule.Pattern, ErrorMessage = EmailRule.Message), StringLength(100), Display(Name = "Email address")]
    public string Email { get; set; } = "";

    [Required, RegularExpression(Rules.Phone, ErrorMessage = "Enter a valid Egyptian mobile number (11 digits)."), Display(Name = "Phone number")]
    public string Phone { get; set; } = "";

    [Required, DataType(DataType.Date), Display(Name = "Date of birth")]
    public DateOnly? DateOfBirth { get; set; }

    [Required]
    public Gender? Gender { get; set; }

    // Optional: for someone who cannot set a password on their own.
    [RegularExpression(PasswordRule.Pattern, ErrorMessage = PasswordRule.Message), DataType(DataType.Password), Display(Name = "Password (optional)")]
    public string? Password { get; set; }

    public PersonInput ToPerson(string? photoPath = null) => new(Name, Email, Phone, DateOfBirth, Gender, photoPath);

    protected void Fill(User user)
    {
        Id = user.Id;
        Name = user.Name;
        Email = user.Email;
        Phone = user.Phone;
        DateOfBirth = user.DateOfBirth;
        Gender = user.Gender;
    }
}

public class MemberForm : PersonForm
{
    public IFormFile? Photo { get; set; }
    public string? CurrentPhoto { get; set; }

    public static MemberForm From(Member m)
    {
        var form = new MemberForm { CurrentPhoto = m.PhotoPath };
        form.Fill(m);
        return form;
    }
}

public class TrainerForm : PersonForm
{
    [Required] public TrainerSpecialty? Specialty { get; set; }

    public TrainerInput ToInput() => new(ToPerson(), Specialty!.Value);

    public static TrainerForm From(Trainer t)
    {
        var form = new TrainerForm { Specialty = t.Specialty };
        form.Fill(t);
        return form;
    }
}

public class PlanForm
{
    public int Id { get; set; }
    [Required, StringLength(50), Display(Name = "Plan name")] public string Name { get; set; } = "";
    [StringLength(200)] public string? Description { get; set; }
    [Required, Range(1, 365), Display(Name = "Duration (days)")] public int? DurationDays { get; set; }
    [Required, Range(0, 99999999), Display(Name = "Price (EGP)")] public decimal? Price { get; set; }

    public PlanInput ToInput() => new(Name, Description, DurationDays!.Value, Price!.Value);

    public static PlanForm From(Plan p) => new()
    {
        Id = p.Id, Name = p.Name, Description = p.Description, DurationDays = p.DurationDays, Price = p.Price
    };
}

public class MembershipForm
{
    [Required, Display(Name = "Member")] public int? MemberId { get; set; }
    [Required, Display(Name = "Plan")] public int? PlanId { get; set; }

    [Required, DataType(DataType.Date), Display(Name = "Start date")]
    public DateOnly? StartDate { get; set; }
}

public class SessionForm
{
    public int Id { get; set; }

    [Required, StringLength(500), Display(Name = "Session title")] public string Description { get; set; } = "";
    [Required, Display(Name = "Trainer")] public int? TrainerId { get; set; }
    [Required, Range(1, 25), Display(Name = "Capacity (1–25)")] public int? Capacity { get; set; }
    [Required, Display(Name = "Hall")] public Hall? Hall { get; set; }

    [Required, Display(Name = "Start date & time"), DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    public DateTime? StartDate { get; set; }

    [Required, Display(Name = "End date & time"), DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    public DateTime? EndDate { get; set; }

    public SessionInput ToInput() =>
        new(Description, Capacity!.Value, StartDate!.Value, EndDate!.Value, TrainerId!.Value, Hall!.Value);

    public static SessionForm From(TrainingSession s) => new()
    {
        Id = s.Id, Description = s.Description, TrainerId = s.TrainerId, 
        Capacity = s.Capacity, Hall = s.Hall, StartDate = s.StartDate, EndDate = s.EndDate
    };
}

public class BookingForm
{
    [Required, Display(Name = "Member")] public int? MemberId { get; set; }
    [Required, Display(Name = "Session")] public int? SessionId { get; set; }
}
