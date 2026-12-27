using Gym.Application.Interfaces;
using Gym.Presentaion.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym.Presentaion.Controllers;

public class SessionsController(ISessionService sessions, ITrainerService trainers) : AdminController
{
    public async Task<IActionResult> Index() => View(await sessions.ListAsync());

    [HttpGet] public Task<IActionResult> Create() => FormView(new SessionForm());

    [HttpPost]
    public async Task<IActionResult> Create(SessionForm form)
    {
        form.Id = 0;
        if (ModelState.IsValid && Check(await sessions.CreateAsync(form.ToInput())))
        {
            TempData["Ok"] = "Saved successfully.";
            return RedirectToAction(nameof(Index));
        }
        return await FormView(form);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id) =>
        await sessions.GetAsync(id) is { } session ? await FormView(SessionForm.From(session)) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Edit(int id, SessionForm form)
    {
        form.Id = id;
        if (ModelState.IsValid && Check(await sessions.UpdateAsync(id, form.ToInput())))
        {
            TempData["Ok"] = "Saved successfully.";
            return RedirectToAction(nameof(Index));
        }
        return await FormView(form);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id) =>
        Done(await sessions.DeleteAsync(id), "Deleted successfully.");

    private async Task<IActionResult> FormView(SessionForm form)
    {
        ViewBag.Titles = (await trainers.ListAsync()).Where(t => t.IsActive)
            .ToDictionary(t => t.Id.ToString(), t => SessionTitles.For(t.Specialty));
        ViewBag.Trainers = (await trainers.ListAsync()).Where(t => t.IsActive)
            .Select(t => new SelectListItem($"{t.Name} · {t.Specialty.Label()}", t.Id.ToString()));
        return View("Form", form);
    }
}
