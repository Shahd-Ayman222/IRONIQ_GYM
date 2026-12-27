using Gym.Application.Interfaces;
using Gym.Presentaion.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Presentaion.Controllers;

public class TrainersController(ITrainerService trainers, IAccountService accounts,
                                Gym.Presentaion.Models.PhotoStorage photos) : AdminController
{
    public async Task<IActionResult> Index() => View(await trainers.ListAsync());

    [HttpGet] public IActionResult Create() => View("Form", new TrainerForm());

    [HttpPost]
    public async Task<IActionResult> Create(TrainerForm form)
    {
        form.Id = 0;
        if (ModelState.IsValid && Check(await trainers.CreateAsync(form.ToInput())))
        {
            var added = (await trainers.ListAsync()).First(t => t.Email.Equals(form.Email.Trim(), StringComparison.OrdinalIgnoreCase));
            await GiveAccessAsync(accounts, added.Id, form.Password);
            TempData["Ok"] = "Saved successfully.";
            return RedirectToAction(nameof(Index));
        }
        return View("Form", form);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id) =>
        await trainers.GetAsync(id) is { } trainer ? View("Form", TrainerForm.From(trainer)) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Edit(int id, TrainerForm form)
    {
        form.Id = id;
        if (ModelState.IsValid && Check(await trainers.UpdateAsync(id, form.ToInput())))
        {
            if (!string.IsNullOrEmpty(form.Password)) await GiveAccessAsync(accounts, id, form.Password);
                TempData["Ok"] = "Saved successfully.";
            return RedirectToAction(nameof(Index));
        }
        return View("Form", form);
    }

    [HttpPost]
    public async Task<IActionResult> SetActive(int id, bool active) =>
        Done(await trainers.SetActiveAsync(id, active), active ? "Trainer activated." : "Trainer deactivated.");

    [HttpPost]
    public async Task<IActionResult> PasswordLink(int id)
    {
        if (await trainers.GetAsync(id) is null || !await ShowPasswordLinkAsync(accounts, id))
            TempData["Error"] = "Could not create the link.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var photo = (await trainers.GetAsync(id))?.PhotoPath;
        var result = await trainers.DeleteAsync(id);
        if (result.Ok) photos.Delete(photo);
        return Done(result, "Deleted successfully.");
    }
}
