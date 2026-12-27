using Gym.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Presentaion.Controllers;

// The owner only: a temporary admin cannot give or remove the role.
public class AdminAccessController(AdminAccess access) : AdminController
{
    public async Task<IActionResult> Index()
    {
        if (AdminAccess.IsTemporary(User)) return Forbid();
        ViewBag.Candidates = await access.CandidatesAsync();
        return View(await access.CurrentAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Grant(string userId, string duration, DateOnly? until)
    {
        if (AdminAccess.IsTemporary(User)) return Forbid();
        DateTime? end = duration switch
        {
            "day" => DateTime.UtcNow.AddDays(1),
            "week" => DateTime.UtcNow.AddDays(7),
            "month" => DateTime.UtcNow.AddMonths(1),
            // The chosen day counts to its end.
            "date" when until is { } d && d < DateOnly.MaxValue => d.AddDays(1).ToDateTime(TimeOnly.MinValue).ToUniversalTime(),
            _ => null
        };
        var error = end is null || string.IsNullOrEmpty(userId)
            ? "Choose a person and a duration."
            : await access.GrantAsync(userId, end.Value);
        if (error is null) TempData["Ok"] = "Admin access given.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Revoke(string userId)
    {
        if (AdminAccess.IsTemporary(User)) return Forbid();
        await access.RevokeAsync(userId);
        TempData["Ok"] = "Admin access removed.";
        return RedirectToAction(nameof(Index));
    }
}
