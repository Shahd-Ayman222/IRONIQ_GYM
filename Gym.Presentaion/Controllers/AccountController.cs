using System.Text;
using Gym.Application.Interfaces;
using Gym.Presentaion.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace Gym.Presentaion.Controllers;

[AutoValidateAntiforgeryToken]
public class AccountController(IAuthService auth, IAccountService accounts) : Controller
{
    private bool SignedIn => User.Identity?.IsAuthenticated == true;

    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        if (SignedIn) return RedirectToAction(nameof(Done), new { returnUrl });
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpGet]
    public IActionResult Register() =>
        SignedIn ? RedirectToAction(nameof(Done)) : View(new RegisterViewModel());

    [HttpGet]
    public IActionResult AccessDenied() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var result = await auth.LoginAsync(model.Email, model.Password, model.RememberMe);
        if (result.Succeeded) return RedirectToAction(nameof(Done), new { returnUrl });

        if (result.IsNotAllowed)
            return RedirectToAction(nameof(VerifyCode), new { email = model.Email, purpose = "confirm" });

        ModelState.AddModelError("", result.IsLockedOut
            ? "This account is locked or deactivated. Contact the gym, or try again later."
            : "Wrong email or password.");
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (SignedIn) return RedirectToAction(nameof(Done));
        if (model.IsTrainer && model.Specialty is null)
            ModelState.AddModelError(nameof(model.Specialty), "Select specialty");
        if (!ModelState.IsValid) return View(model);

        var result = await accounts.SignUpAsync(new(new(model.Name, model.Email, model.Phone),
            model.Password, model.IsTrainer ? model.Specialty : null));
        if (!result.Ok)
        {
            ModelState.AddModelError(result.Field, result.Error!);
            return View(model);
        }

        return RedirectToAction(nameof(VerifyCode), new { email = model.Email, purpose = "confirm" });
    }

    [HttpGet]
    public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

    [HttpPost]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        await accounts.SendCodeAsync(model.Email, "reset");
        return RedirectToAction(nameof(VerifyCode), new { email = model.Email, purpose = "reset" });
    }

    [HttpGet]
    public IActionResult VerifyCode(string email, string purpose)
    {
        ModelState.Clear();
        return View(new VerifyCodeViewModel { Email = email, Purpose = purpose });
    }

    [HttpPost]
    public async Task<IActionResult> VerifyCode(VerifyCodeViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        if (model.Purpose == "reset")
        {
            if (await accounts.VerifyResetCodeAsync(model.Email, model.Code) is { } link)
                return RedirectToAction(nameof(SetPassword), new
                {
                    userId = link.UserId,
                    token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(link.Token))
                });
        }
        else if (await accounts.ConfirmEmailAsync(model.Email, model.Code))
        {
            TempData["Info"] = "Email confirmed. Trainers can log in after the gym activates the account.";
            // A signed-in member is forwarded from here; an inactive trainer sees the message.
            return RedirectToAction(nameof(Login));
        }

        ModelState.AddModelError("", "Wrong or expired code.");
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ResendCode(string email, string purpose)
    {
        if (!string.IsNullOrWhiteSpace(email))
            await accounts.SendCodeAsync(email, purpose == "reset" ? "reset" : "confirm");
        TempData["Info"] = "If the account exists, a new code is on its way and the old one stops working (one every 30 seconds).";
        return RedirectToAction(nameof(VerifyCode), new { email, purpose });
    }

    [HttpGet]
    public IActionResult SetPassword(string userId, string token) =>
        View(new SetPasswordViewModel { UserId = userId, Token = token });

    [HttpPost]
    public async Task<IActionResult> SetPassword(SetPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        string token;
        try { token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Token)); }
        catch (FormatException) { token = ""; }

        var result = await accounts.SetPasswordAsync(model.UserId, token, model.Password);
        if (!result.Ok)
        {
            ModelState.AddModelError("", result.Error!);
            return View(model);
        }
        TempData["Info"] = "Password saved. You can log in now.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    public IActionResult External(string provider, string? returnUrl)
    {
        var url = Url.Action(nameof(ExternalCallback), new { returnUrl })!;
        return Challenge(auth.ExternalProperties(provider, url), provider);
    }

    public async Task<IActionResult> ExternalCallback(string? returnUrl)
    {
        var error = await auth.ExternalLoginAsync();
        if (error is null) return RedirectToAction(nameof(Done), new { returnUrl });

        TempData["Error"] = error;
        return RedirectToAction(nameof(Login), new { returnUrl });
    }

    [Authorize]
    public IActionResult Done(string? returnUrl)
    {
        if (Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return User.IsInRole("Admin")
            ? RedirectToAction("Index", "Dashboard")
            : RedirectToAction("Index", "Profile");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await auth.LogoutAsync();
        return RedirectToAction("Index", "Home");
    }
}
