using Gym.Application.Interfaces;
using Gym.Presentaion.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Presentaion.Controllers;

public class MembersController(IMemberService members, IAccountService accounts,
                               PhotoStorage photos) : AdminController
{
    // Deactivated members are hidden from the list; they stay in the archive.
    public async Task<IActionResult> Index(bool archived = false)
    {
        var all = await members.ListAsync();
        ViewBag.Archived = archived;
        ViewBag.ArchivedCount = all.Count(m => !m.IsActive);
        return View(all.Where(m => m.IsActive != archived).ToList());
    }

    public async Task<IActionResult> Details(int id) =>
        await members.GetAsync(id) is { } member ? View(member) : NotFound();

    [HttpGet] public IActionResult Create() => View("Form", new MemberForm());

    [HttpPost]
    public async Task<IActionResult> Create(MemberForm form)
    {
        form.Id = 0;
        if (ModelState.IsValid)
        {
            var (photo, error) = await photos.SaveAsync(form.Photo);
            if (error is not null) ModelState.AddModelError(nameof(form.Photo), error);
            else if (Check(await members.CreateAsync(form.ToPerson(photo))))
            {
                var added = (await members.ListAsync()).First(m => m.Email.Equals(form.Email.Trim(), StringComparison.OrdinalIgnoreCase));
                await GiveAccessAsync(accounts, added.Id, form.Password);
                TempData["Ok"] = "Saved successfully.";
                return RedirectToAction(nameof(Details), new { id = added.Id });
            }
            else photos.Delete(photo);
        }
        return View("Form", form);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id) =>
        await members.GetAsync(id) is { } member ? View("Form", MemberForm.From(member)) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Edit(int id, MemberForm form)
    {
        form.Id = id;
        if (await members.GetAsync(id) is not { } member) return NotFound();
        var old = form.CurrentPhoto = member.PhotoPath;
        if (ModelState.IsValid)
        {
            var (photo, error) = await photos.SaveAsync(form.Photo);
            if (error is not null) ModelState.AddModelError(nameof(form.Photo), error);
            else if (Check(await members.UpdateAsync(id, form.ToPerson(photo))))
            {
                if (photo is not null) photos.Delete(old);
                if (!string.IsNullOrEmpty(form.Password)) await GiveAccessAsync(accounts, id, form.Password);
                TempData["Ok"] = "Saved successfully.";
                return RedirectToAction(nameof(Index));
            }
            else photos.Delete(photo);
        }
        return View("Form", form);
    }

    [HttpPost]
    public async Task<IActionResult> PasswordLink(int id)
    {
        if (await members.GetAsync(id) is null || !await ShowPasswordLinkAsync(accounts, id))
            TempData["Error"] = "Could not create the link.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> SetActive(int id, bool active)
    {
        var result = await members.SetActiveAsync(id, active);
        if (result.Ok) TempData["Ok"] = active ? "Member activated." : "Member deactivated.";
        else TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var photo = (await members.GetAsync(id))?.PhotoPath;
        var result = await members.DeleteAsync(id);
        if (result.Ok) photos.Delete(photo);
        return Done(result, "Deleted successfully.");
    }
}
