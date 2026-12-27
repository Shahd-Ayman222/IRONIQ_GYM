using System.ComponentModel.DataAnnotations;
using Gym.Application;
using Gym.Application.Interfaces;
using Gym.Domain.Entities;
using Gym.Domain.Enums;

namespace Gym.Presentaion.Models;

// The same rules Identity enforces, checked together with the rest of the form.
public static class PasswordRule
{
    public const string Pattern = "^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[^a-zA-Z0-9]).{8,}$";
    public const string Message = "Use at least 8 characters with an uppercase letter, a lowercase letter, a number and a symbol.";
}

// Emails are written in small letters only. Sign-in is left open so old accounts still work.
public static class EmailRule
{
    public const string Pattern = @"^[^@\sA-Z]+@[^@\sA-Z]+\.[^@\sA-Z]+$";
    public const string Message = "Enter a valid email in small letters only (no capital letters).";
}

public class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    public bool RememberMe { get; set; }
}

// Sign-up asks for the basics only; the rest is filled in later from "My profile".
public class RegisterViewModel
{
    public bool IsTrainer { get; set; }
    public TrainerSpecialty? Specialty { get; set; }

    [Required, StringLength(50, MinimumLength = 3), RegularExpression(Rules.Name, ErrorMessage = Rules.NameMessage), Display(Name = "Full name")] public string Name { get; set; } = "";
    [Required, EmailAddress, RegularExpression(EmailRule.Pattern, ErrorMessage = EmailRule.Message), StringLength(100)] public string Email { get; set; } = "";
    [Required, RegularExpression("^01[0125][0-9]{8}$", ErrorMessage = "Enter a valid Egyptian mobile number (11 digits)."), Display(Name = "Phone number")]
    public string Phone { get; set; } = "";
    [Required, RegularExpression(PasswordRule.Pattern, ErrorMessage = PasswordRule.Message), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";
    [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the terms.")]
    public bool AcceptTerms { get; set; }
}

public class SetPasswordViewModel
{
    [Required] public string UserId { get; set; } = "";
    [Required] public string Token { get; set; } = "";
    [Required, RegularExpression(PasswordRule.Pattern, ErrorMessage = PasswordRule.Message), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";
}

public class AdminAccountForm
{
    public const string PhotoClaim = "photo";
    public string? CurrentPhoto { get; set; }

    [Required, StringLength(50, MinimumLength = 2), RegularExpression(Rules.Name, ErrorMessage = Rules.NameMessage), Display(Name = "First name")] public string FirstName { get; set; } = "";
    [Required, StringLength(50, MinimumLength = 2), RegularExpression(Rules.Name, ErrorMessage = Rules.NameMessage), Display(Name = "Last name")] public string LastName { get; set; } = "";
    [Required, EmailAddress, RegularExpression(EmailRule.Pattern, ErrorMessage = EmailRule.Message), StringLength(100), Display(Name = "Email address")] public string Email { get; set; } = "";
    [RegularExpression("^01[0125][0-9]{8}$", ErrorMessage = "Enter a valid Egyptian mobile number (11 digits)."), Display(Name = "Phone number")]
    public string? Phone { get; set; }
}

public class ChangePasswordForm
{
    [Required, DataType(DataType.Password), Display(Name = "Current password")] public string CurrentPassword { get; set; } = "";
    [Required, RegularExpression(PasswordRule.Pattern, ErrorMessage = PasswordRule.Message), DataType(DataType.Password), Display(Name = "New password")] public string NewPassword { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(NewPassword)), Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";
}

// First visit after Google / Facebook: there is no member file yet.
public class FinishSignUpForm
{
    [Required, StringLength(50, MinimumLength = 3), RegularExpression(Rules.Name, ErrorMessage = Rules.NameMessage), Display(Name = "Full name")] public string Name { get; set; } = "";
    [Required, RegularExpression("^01[0125][0-9]{8}$", ErrorMessage = "Enter a valid Egyptian mobile number (11 digits)."), Display(Name = "Phone number")]
    public string Phone { get; set; } = "";
}

// "My profile" of a member or a trainer.
public class ProfileForm
{
    [Required, StringLength(50, MinimumLength = 3), RegularExpression(Rules.Name, ErrorMessage = Rules.NameMessage), Display(Name = "Full name")] public string Name { get; set; } = "";
    [Required, RegularExpression("^01[0125][0-9]{8}$", ErrorMessage = "Enter a valid Egyptian mobile number (11 digits)."), Display(Name = "Phone number")]
    public string Phone { get; set; } = "";
    [Required, DataType(DataType.Date), Display(Name = "Date of birth")] public DateOnly? DateOfBirth { get; set; }
    [Required] public Gender? Gender { get; set; }

    public PersonDetails Details() => new(DateOfBirth!.Value, Gender!.Value, null, null, null);

    public void Fill(User user)
    {
        Name = user.Name;
        Phone = user.Phone;
        DateOfBirth = user.DateOfBirth;
        Gender = user.Gender;
    }
}

public class MemberProfileForm : ProfileForm
{
    public IFormFile? Photo { get; set; }

    public MemberProfile ToProfile(string? photoPath) => new(Details(), photoPath);
}

public class TrainerProfileForm : ProfileForm
{
    [Required] public TrainerSpecialty? Specialty { get; set; }

    public IFormFile? Photo { get; set; }

    public TrainerProfile ToProfile(string? photoPath) => new(Details(), Specialty!.Value, photoPath);
}

public class ForgotPasswordViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
}

public class VerifyCodeViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Purpose { get; set; } = "";
    [Required, RegularExpression("^[0-9]{6}$", ErrorMessage = "Enter the 6 digits."), Display(Name = "Code")]
    public string Code { get; set; } = "";
}
