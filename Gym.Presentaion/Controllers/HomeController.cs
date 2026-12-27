using System.Diagnostics;
using Gym.Presentaion.Models;
using Gym.Application.Interfaces;
using Gym.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Presentaion.Controllers;

public class HomeController(ITrainerService trainers, ISessionService sessions,
                            IBookingService bookings, IPlanService plans) : Controller
{
    public async Task<IActionResult> Index()
    {
        var active = (await plans.ListAsync()).Where(p => p.IsActive).OrderBy(p => p.Price).ToList();
        ViewBag.Cards = (await CardsAsync())
            .OrderByDescending(c => c.Average ?? 0).ThenByDescending(c => c.Ratings).ToList();
        ViewBag.From = active.FirstOrDefault()?.Price;
        return View(active);
    }

    public async Task<IActionResult> Explore(string? category, string? q, int minRating, string? sort)
    {
        var cards = await CardsAsync();
        if (Enum.TryParse<TrainerSpecialty>(category, true, out var specialty))
            cards = cards.Where(c => c.Trainer.Specialty == specialty).ToList();
        if (!string.IsNullOrWhiteSpace(q))
            cards = cards.Where(c => c.Trainer.Name.Contains(q.Trim(), StringComparison.OrdinalIgnoreCase)
                || c.Trainer.Specialty.Label().Contains(q.Trim(), StringComparison.OrdinalIgnoreCase)
                || SpecialtyLook.Of(c.Trainer.Specialty).Ar.Contains(q.Trim())).ToList();
        if (minRating > 0) cards = cards.Where(c => c.Average >= minRating).ToList();
        cards = (sort == "name" ? cards.OrderBy(c => c.Trainer.Name)
            : cards.OrderByDescending(c => c.Average ?? 0).ThenByDescending(c => c.Ratings)).ToList();
        ViewBag.From = (await plans.ListAsync()).Where(p => p.IsActive).Min(p => (decimal?)p.Price);
        return View(cards);
    }

    public async Task<IActionResult> Details(int id)
    {
        if ((await CardsAsync()).FirstOrDefault(c => c.Trainer.Id == id) is not { } card) return NotFound();
        ViewBag.From = (await plans.ListAsync()).Where(p => p.IsActive).Min(p => (decimal?)p.Price);
        return View(card);
    }

    private async Task<List<TrainerCard>> CardsAsync()
    {
        var upcoming = (await sessions.ListAsync()).Where(s => s.StartDate > Gym.Application.AppClock.Now).ToList();
        var rated = (await bookings.ListAsync()).Where(b => b.Rating is not null).ToList();
        return (await trainers.ListAsync()).Where(t => t.IsActive).Select(t =>
        {
            var mine = rated.Where(b => b.Session.TrainerId == t.Id).ToList();
            return new TrainerCard(t,
                mine.Count == 0 ? null : mine.Average(b => b.Rating!.Value), mine.Count,
                mine.Where(b => b.Comment is not null).Select(b => b.Comment!).ToList(),
                upcoming.Where(s => s.TrainerId == t.Id).OrderBy(s => s.StartDate).ToList());
        }).ToList();
    }

    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
