using Gym.Application.Interfaces;
using Gym.Presentaion.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym.Presentaion.Controllers;

public class BookingsController(IBookingService bookings,
                                IMemberService members,
                                ISessionService sessions) : AdminController
{
    public async Task<IActionResult> Index() => View((await bookings.ListAsync()).Where(b => b.Member.IsActive).ToList());

    [HttpGet] public Task<IActionResult> Create() => FormView(new BookingForm());

    [HttpPost]
    public async Task<IActionResult> Create(BookingForm form)
    {
        if (ModelState.IsValid && Check(await bookings.BookAsync(form.MemberId!.Value, form.SessionId!.Value)))
        {
            TempData["Ok"] = "Booking created.";
            return RedirectToAction(nameof(Index));
        }
        return await FormView(form);
    }

    [HttpPost]
    public async Task<IActionResult> Attend(int id) =>
        Done(await bookings.AttendAsync(id), "Attendance updated.");

    [HttpPost]
    public async Task<IActionResult> Cancel(int id) =>
        Done(await bookings.CancelAsync(id), "Booking cancelled.");

    [HttpPost]
    public async Task<IActionResult> RemoveComment(int id) =>
        Done(await bookings.RemoveCommentAsync(id), "Comment removed.");

    private async Task<IActionResult> FormView(BookingForm form)
    {
        ViewBag.Members = new SelectList((await members.ListAsync()).Where(m => m.IsActive), "Id", "Name");
        ViewBag.Sessions = (await sessions.ListAsync())
            .Where(s => s.StartDate > Gym.Application.AppClock.Now)
            .OrderBy(s => s.StartDate)
            .Select(s => new SelectListItem(
                $"{s.Description} · {s.StartDate:dd MMM, hh:mm tt} · {s.Bookings.Count}/{s.Capacity}", s.Id.ToString()));
        return View("Form", form);
    }
}
