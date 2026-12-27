using Gym.Application.Interfaces;
using Gym.Presentaion.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Presentaion.Controllers;

public class PlansController(IPlanService plans) : AdminController
{
    public async Task<IActionResult> Index() => View(await plans.ListAsync());

    [HttpGet] public IActionResult Create() => View("Form", new PlanForm());

    [HttpPost]
    public async Task<IActionResult> Create(PlanForm form)
    {
        form.Id = 0;
        if (ModelState.IsValid && Check(await plans.CreateAsync(form.ToInput())))
        {
            TempData["Ok"] = "Saved successfully.";
            return RedirectToAction(nameof(Index));
        }
        return View("Form", form);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id) =>
        await plans.GetAsync(id) is { } plan ? View("Form", PlanForm.From(plan)) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Edit(int id, PlanForm form)
    {
        form.Id = id;
        if (ModelState.IsValid && Check(await plans.UpdateAsync(id, form.ToInput())))
        {
            TempData["Ok"] = "Saved successfully.";
            return RedirectToAction(nameof(Index));
        }
        return View("Form", form);
    }

    [HttpPost]
    public async Task<IActionResult> Toggle(int id) =>
        Done(await plans.ToggleAsync(id), "Plan status updated.");
}
