using Gym.Application.Interfaces;
using Gym.Presentaion.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym.Presentaion.Controllers;

public class MembershipsController(IMembershipService memberships,
                                   IMemberService members,
                                   IPlanService plans) : AdminController
{
    public async Task<IActionResult> Index() => View((await memberships.ListAsync()).Where(m => m.Member.IsActive).ToList());

    [HttpGet]
    public async Task<IActionResult> Create(int? memberId) =>
        await FormView(new MembershipForm { MemberId = memberId, StartDate = DateOnly.FromDateTime(Gym.Application.AppClock.Today) });

    [HttpPost]
    public async Task<IActionResult> Create(MembershipForm form)
    {
        if (ModelState.IsValid && Check(await memberships.AssignAsync(form.MemberId!.Value, form.PlanId!.Value, form.StartDate!.Value)))
        {
            TempData["Ok"] = "Membership assigned.";
            return RedirectToAction(nameof(Index));
        }
        return await FormView(form);
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id) =>
        Done(await memberships.CancelAsync(id), "Membership cancelled.");

    private async Task<IActionResult> FormView(MembershipForm form)
    {
        ViewBag.Members = new SelectList((await members.ListAsync()).Where(m => m.IsActive), "Id", "Name");
        ViewBag.Plans = (await plans.ListAsync()).Where(p => p.IsActive)
            .Select(p => new SelectListItem($"{p.Name} · {p.DurationDays} days · EGP {p.Price:N0}", p.Id.ToString()));
        return View("Form", form);
    }
}
