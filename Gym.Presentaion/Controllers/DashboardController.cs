using System.Security.Claims;
using Gym.Application.Interfaces;
using Gym.Application.Services;
using Gym.Domain.Entities;
using Gym.Presentaion.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Presentaion.Controllers;

public class DashboardController(IDashboardService dashboard, IAccountService accounts,
                                 UserManager<ApplicationUser> users, PhotoStorage photos) : AdminController
{
    public async Task<IActionResult> Index() => View(await dashboard.GetStatsAsync());

    // "My account": the admin edits their own name, email, phone and password.
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        if (AdminAccess.IsTemporary(User)) return RedirectToAction("Index", "Profile");
        var user = (await users.GetUserAsync(User))!;
        return View(new AdminAccountForm
        {
            FirstName = user.FirstName ?? "", LastName = user.LastName ?? "",
            Email = user.Email!, Phone = user.PhoneNumber,
            CurrentPhoto = (await PhotoClaimAsync(user))?.Value
        });
    }

    [HttpPost]
    public async Task<IActionResult> Profile(AdminAccountForm form)
    {
        if (AdminAccess.IsTemporary(User)) return Forbid();
        var user = (await users.GetUserAsync(User))!;
        form.CurrentPhoto = (await PhotoClaimAsync(user))?.Value;
        if (ModelState.IsValid && Check(await accounts.UpdateAccountAsync(user, form.FirstName, form.LastName, form.Email, form.Phone)))
        {
            TempData["Ok"] = "Saved successfully.";
            return RedirectToAction(nameof(Profile));
        }
        return View(form);
    }

    // The photo is saved on its own, as soon as it is picked.
    [HttpPost]
    public async Task<IActionResult> Photo(IFormFile? photo)
    {
        if (AdminAccess.IsTemporary(User)) return Forbid();
        var user = (await users.GetUserAsync(User))!;
        var old = await PhotoClaimAsync(user);
        var (path, error) = await photos.SaveAsync(photo);
        if (path is null)
        {
            TempData["Error"] = error ?? "Choose a JPG, PNG or WEBP image.";
            return RedirectToAction(nameof(Profile));
        }
        var claim = new Claim(AdminAccountForm.PhotoClaim, path);
        var saved = old is null
            ? await users.AddClaimAsync(user, claim)
            : await users.ReplaceClaimAsync(user, old, claim);
        if (saved.Succeeded)
        {
            photos.Delete(old?.Value);
            TempData["Ok"] = "Photo updated.";
        }
        else
        {
            photos.Delete(path);
            TempData["Error"] = "Could not save the photo.";
        }
        return RedirectToAction(nameof(Profile));
    }

    [HttpPost]
    public async Task<IActionResult> RemovePhoto()
    {
        if (AdminAccess.IsTemporary(User)) return Forbid();
        var user = (await users.GetUserAsync(User))!;
        if (await PhotoClaimAsync(user) is { } old)
        {
            if ((await users.RemoveClaimAsync(user, old)).Succeeded)
            {
                photos.Delete(old.Value);
                TempData["Ok"] = "Photo removed.";
            }
            else TempData["Error"] = "Could not save the photo.";
        }
        return RedirectToAction(nameof(Profile));
    }

    private async Task<Claim?> PhotoClaimAsync(ApplicationUser user) =>
        (await users.GetClaimsAsync(user)).FirstOrDefault(c => c.Type == AdminAccountForm.PhotoClaim);

    [HttpPost]
    public async Task<IActionResult> Password(ChangePasswordForm form)
    {
        if (AdminAccess.IsTemporary(User)) return Forbid();
        var user = (await users.GetUserAsync(User))!;
        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return RedirectToAction(nameof(Profile));
        }
        return Done(await accounts.ChangePasswordAsync(user, form.CurrentPassword, form.NewPassword),
            "Password changed.", nameof(Profile));
    }
}
