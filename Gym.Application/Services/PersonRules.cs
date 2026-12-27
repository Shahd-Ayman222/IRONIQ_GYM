using Gym.Application.Interfaces;

namespace Gym.Application.Services;

internal static class PersonRules
{
    public static async Task<Result> CheckAsync(IPersonRepository people, PersonInput input, int id)
    {
        var valid = input.Validate();
        if (!valid.Ok) return valid;
        if (await people.EmailTakenAsync(input.Email.Trim(), id))
            return new("This email is already used.", "Email");
        if (await people.PhoneTakenAsync(input.Phone.Trim(), id))
            return new("This phone number is already used.", "Phone");
        return Result.Success;
    }
}
