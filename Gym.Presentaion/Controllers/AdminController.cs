using System.Text;
using Gym.Application;
using Gym.Application.Interfaces;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Presentaion.Controllers;

// Base for every management page: the gym owner (Admin role) only.
[Authorize(Roles = "Admin")]
[AutoValidateAntiforgeryToken]
public abstract class AdminController : Controller
{
    protected bool Check(Result result)
    {
        if (!result.Ok) ModelState.AddModelError(result.Field, result.Error!);
        return result.Ok;
    }

    // A link the admin copies to the member / trainer (WhatsApp, SMS...).
    protected async Task<bool> ShowPasswordLinkAsync(IAccountService accounts, int personId)
    {
        var link = await accounts.PasswordLinkAsync(personId);
        if (link is null) return false;
        TempData["Link"] = Url.Action("SetPassword", "Account",
            new { userId = link.UserId, token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(link.Token)) },
            Request.Scheme);
        return true;
    }

    // With a password the person can log in straight away; without one the admin gets a link to send.
    protected async Task GiveAccessAsync(IAccountService accounts, int personId, string? password)
    {
        if (string.IsNullOrEmpty(password))
        {
            await ShowPasswordLinkAsync(accounts, personId);
            return;
        }
        var link = await accounts.PasswordLinkAsync(personId);
        var result = link is null ? null : await accounts.SetPasswordAsync(link.UserId, link.Token, password);
        if (result is not { Ok: true })
            TempData["Error"] = result?.Error ?? "Could not set the password.";
    }

    protected IActionResult Done(Result result, string success, string action = "Index")
    {
        if (result.Ok) TempData["Ok"] = success;
        else TempData["Error"] = result.Error;
        return RedirectToAction(action);
    }
}
