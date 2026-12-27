using Gym.Application.Interfaces;
using Gym.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Presentaion.Controllers;

// The trainer or admin shows a QR code; the member scans it with their own phone.
[Authorize]
[AutoValidateAntiforgeryToken]
public class CheckInController(ISessionService sessions, IBookingService bookings,
                               UserManager<ApplicationUser> users, IDataProtectionProvider protection) : Controller
{
    // The QR changes every 3 minutes; one extra minute lets a late scan still confirm.
    private ITimeLimitedDataProtector Protector => protection.CreateProtector("checkin").ToTimeLimitedDataProtector();

    [Authorize(Roles = "Admin,Trainer")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Show(int id)
    {
        if (await sessions.GetAsync(id) is not { } session) return NotFound();
        if (User.IsInRole("Trainer") && !User.IsInRole("Admin") && (await users.GetUserAsync(User))!.PersonId != session.TrainerId)
            return NotFound();

        var code = Protector.Protect(id.ToString(), TimeSpan.FromMinutes(4));
        ViewBag.Link = Url.Action("Index", "CheckIn", new { code }, Request.Scheme);
        ViewBag.LocalOnly = Request.Host.Host is "localhost" or "127.0.0.1";
        return View(session);
    }

    // Scanning only opens the page; attendance is saved by the button (POST).
    [Authorize(Roles = "Member")]
    public IActionResult Index(string code) => View(model: code);

    [HttpPost, Authorize(Roles = "Member"), ActionName("Index")]
    public async Task<IActionResult> Confirm(string code)
    {
        int sessionId;
        try { sessionId = int.Parse(Protector.Unprotect(code)); }
        catch (System.Security.Cryptography.CryptographicException)
        {
            TempData["Error"] = "This code has expired. Scan it again.";
            return RedirectToAction("Index", "Profile");
        }

        if ((await users.GetUserAsync(User))!.PersonId is not { } memberId) return NotFound();
        var result = await bookings.CheckInAsync(memberId, sessionId);
        if (result.Ok) TempData["Ok"] = "Attendance recorded.";
        else TempData["Error"] = result.Error;
        return RedirectToAction("Index", "Profile");
    }
}
