using Gym.Application;
using Gym.Application.Interfaces;
using Gym.Domain.Entities;
using Gym.Presentaion.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Presentaion.Controllers;

// The member's / trainer's own page. The id always comes from the login, never from the request.
[Authorize(Roles = "Member,Trainer")]
[AutoValidateAntiforgeryToken]
public class ProfileController(UserManager<ApplicationUser> users, IAccountService accounts,
                               IMemberService members, ITrainerService trainers,
                               IPlanService plans, ISessionService sessions, PhotoStorage photos,
                               IMembershipService memberships, IBookingService bookings) : Controller
{
    public async Task<IActionResult> Index()
    {
        var user = (await users.GetUserAsync(User))!;
        if (user.PersonId is not { } id) return View("Finish", new FinishSignUpForm());

        if (User.IsInRole("Trainer"))
        {
            if (await trainers.GetAsync(id) is not { } trainer) return NotFound();
            var form = new TrainerProfileForm { Specialty = trainer.Specialty };
            form.Fill(trainer);
            return await TrainerView(trainer, form);
        }

        if (await members.GetAsync(id) is not { } member) return NotFound();
        var profile = new MemberProfileForm();
        profile.Fill(member);
        return await MemberView(member, profile);
    }

    [HttpPost]
    public async Task<IActionResult> Finish(FinishSignUpForm form)
    {
        var user = (await users.GetUserAsync(User))!;
        if (ModelState.IsValid && Check(await accounts.CompleteExternalAsync(user, form.Name, form.Phone)))
            return RedirectToAction(nameof(Index));
        return View("Finish", form);
    }

    [HttpPost, Authorize(Roles = "Member")]
    public async Task<IActionResult> Member(MemberProfileForm form)
    {
        var id = (await users.GetUserAsync(User))!.PersonId;
        if (id is null || await members.GetAsync(id.Value) is not { } member) return NotFound();

        if (ModelState.IsValid)
        {
            var old = member.PhotoPath;
            var (photo, error) = await photos.SaveAsync(form.Photo);
            if (error is not null) ModelState.AddModelError(nameof(form.Photo), error);
            else if (Check(await members.SaveProfileAsync(member.Id, form.Name, form.Phone, form.ToProfile(photo))))
            {
                if (photo is not null) photos.Delete(old);
                TempData["Ok"] = "Saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                photos.Delete(photo);
                member.PhotoPath = old;
            }
        }
        return await MemberView(member, form);
    }

    [HttpPost, Authorize(Roles = "Trainer")]
    public async Task<IActionResult> Trainer(TrainerProfileForm form)
    {
        var id = (await users.GetUserAsync(User))!.PersonId;
        if (id is null || await trainers.GetAsync(id.Value) is not { } trainer) return NotFound();

        if (ModelState.IsValid)
        {
            var old = trainer.PhotoPath;
            var (photo, error) = await photos.SaveAsync(form.Photo);
            if (error is not null) ModelState.AddModelError(nameof(form.Photo), error);
            else if (Check(await trainers.SaveProfileAsync(trainer.Id, form.Name, form.Phone, form.ToProfile(photo))))
            {
                if (photo is not null) photos.Delete(old);
                TempData["Ok"] = "Saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                photos.Delete(photo);
                trainer.PhotoPath = old;
            }
        }
        return await TrainerView(trainer, form);
    }

    // The photo is saved on its own, as soon as it is picked.
    [HttpPost]
    public async Task<IActionResult> Photo(IFormFile? photo)
    {
        if ((await users.GetUserAsync(User))!.PersonId is not { } id) return NotFound();
        var isTrainer = User.IsInRole("Trainer");
        var old = isTrainer ? (await trainers.GetAsync(id))?.PhotoPath : (await members.GetAsync(id))?.PhotoPath;
        var (path, error) = await photos.SaveAsync(photo);
        if (path is null)
        {
            TempData["Error"] = error ?? "Choose a JPG, PNG or WEBP image.";
            return RedirectToAction(nameof(Index));
        }
        var result = isTrainer ? await trainers.SetPhotoAsync(id, path) : await members.SetPhotoAsync(id, path);
        photos.Delete(result.Ok ? old : path);
        return Back(result, "Photo updated.");
    }

    [HttpPost]
    public async Task<IActionResult> RemovePhoto()
    {
        if ((await users.GetUserAsync(User))!.PersonId is not { } id) return NotFound();
        var isTrainer = User.IsInRole("Trainer");
        var old = isTrainer ? (await trainers.GetAsync(id))?.PhotoPath : (await members.GetAsync(id))?.PhotoPath;
        var result = isTrainer ? await trainers.SetPhotoAsync(id, null) : await members.SetPhotoAsync(id, null);
        if (result.Ok) photos.Delete(old);
        return Back(result, "Photo removed.");
    }

    // Payment is not handled yet: the plan starts as soon as the member picks it.
    [HttpPost, Authorize(Roles = "Member")]
    public async Task<IActionResult> Subscribe(int planId, DateOnly startDate)
    {
        if ((await users.GetUserAsync(User))!.PersonId is not { } id) return NotFound();
        return Back(await memberships.AssignAsync(id, planId, startDate), "Membership assigned.");
    }

    [HttpPost, Authorize(Roles = "Member")]
    public async Task<IActionResult> Book(int sessionId)
    {
        if ((await users.GetUserAsync(User))!.PersonId is not { } id) return NotFound();
        return Back(await bookings.BookAsync(id, sessionId), "Booking created.");
    }

    [HttpPost, Authorize(Roles = "Member")]
    public async Task<IActionResult> CancelBooking(int bookingId)
    {
        // A member can only cancel their own booking.
        var id = (await users.GetUserAsync(User))!.PersonId;
        if (id is null || await members.GetAsync(id.Value) is not { } member
            || member.Bookings.All(b => b.Id != bookingId)) return NotFound();
        return Back(await bookings.CancelAsync(bookingId), "Booking cancelled.");
    }

    [HttpPost, Authorize(Roles = "Member")]
    public async Task<IActionResult> Rate(int bookingId, int stars, string? comment)
    {
        if ((await users.GetUserAsync(User))!.PersonId is not { } id) return NotFound();
        return Back(await bookings.RateAsync(id, bookingId, stars, comment), "Thanks for your rating.");
    }

    private IActionResult Back(Result result, string success)
    {
        if (result.Ok) TempData["Ok"] = success;
        else TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> MemberView(Member member, MemberProfileForm form)
    {
        ViewBag.Person = member;
        // Includes each session's trainer.
        ViewBag.Bookings = (await bookings.ListAsync()).Where(b => b.MemberId == member.Id).ToList();
        ViewBag.Plans = (await plans.ListAsync()).Where(p => p.IsActive).ToList();
        ViewBag.Sessions = (await sessions.ListAsync())
            .Where(s => s.StartDate > Gym.Application.AppClock.Now && member.Bookings.All(b => b.SessionId != s.Id))
            .OrderBy(s => s.StartDate).ToList();
        return View("Member", form);
    }

    private async Task<IActionResult> TrainerView(Trainer trainer, TrainerProfileForm form)
    {
        ViewBag.Person = trainer;
        ViewBag.Bookings = (await bookings.ListAsync()).Where(b => b.Session.TrainerId == trainer.Id).ToList();
        ViewBag.Sessions = (await sessions.ListAsync())
            .Where(s => s.TrainerId == trainer.Id && s.EndDate > Gym.Application.AppClock.Now)
            .OrderBy(s => s.StartDate).ToList();
        return View("Trainer", form);
    }

    private bool Check(Result result)
    {
        if (!result.Ok) ModelState.AddModelError(result.Field, result.Error!);
        return result.Ok;
    }
}
