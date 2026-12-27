using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Gym.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym.Presentaion.Models;

public static class SelectLists
{
    public static string Label(this BloodType type) =>
        typeof(BloodType).GetField(type.ToString())?.GetCustomAttribute<DisplayAttribute>()?.Name ?? type.ToString();

    public static IEnumerable<SelectListItem> BloodTypes(this IHtmlHelper _) =>
        Enum.GetValues<BloodType>().Select(t => new SelectListItem(t.Label(), t.ToString()));

    // "GeneralFitness" -> "General Fitness" (CrossFit is one word).
    public static string Label(this TrainerSpecialty value) => value == TrainerSpecialty.CrossFit
        ? "CrossFit"
        : System.Text.RegularExpressions.Regex.Replace(value.ToString(), "(?<=[a-z])(?=[A-Z])", " ");

    public static string Label(this Hall hall) =>
        System.Text.RegularExpressions.Regex.Replace(hall.ToString(), "(?<=[a-z])(?=[A-Z])", " ");

    public static IEnumerable<SelectListItem> Halls(this IHtmlHelper _) =>
        Enum.GetValues<Hall>().Select(h => new SelectListItem(h.Label(), h.ToString()));

    public static IEnumerable<SelectListItem> Specialties(this IHtmlHelper _) =>
        Enum.GetValues<TrainerSpecialty>().Select(t => new SelectListItem(t.Label(), t.ToString()));
}
