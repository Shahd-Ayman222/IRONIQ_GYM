using Gym.Domain.Entities;
using Gym.Domain.Enums;
using Gym.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Gym.Infrastructure.Seed;

// Demo data for development. Runs once, only when "SeedDemoData" is true.
public static class DemoDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        if (!string.Equals(config["SeedDemoData"], "true", StringComparison.OrdinalIgnoreCase)) return;

        var db = services.GetRequiredService<GymDbContext>();
        if (await db.Members.AnyAsync(m => m.Email.EndsWith("@demo.com"))) return;

        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(Gym.Application.AppClock.Today);

        // Plans (reuse a plan that already has the same name)
        var existing = await db.Plans.IgnoreQueryFilters().ToListAsync();
        Plan NewPlan(string name, int days, decimal price, string description)
        {
            var plan = existing.FirstOrDefault(p => p.Name == name);
            if (plan is not null) return plan;
            plan = new Plan { Name = name, DurationDays = days, Price = price, Description = description };
            db.Plans.Add(plan);
            return plan;
        }
        var plans = new[]
        {
            NewPlan("Monthly", 30, 500, "Gym floor access for one month."),
            NewPlan("Quarterly", 90, 1350, "Three months of gym access and group classes."),
            NewPlan("Half Year", 180, 2400, "Six months of gym access and group classes."),
            NewPlan("Annual", 365, 4200, "Full year of access at the best price.")
        };

        var trainers = new[]
        {
            ("Ahmed Hassan", TrainerSpecialty.Bodybuilding, Gender.Male),
            ("Sara Mahmoud", TrainerSpecialty.Yoga, Gender.Female),
            ("Omar Khaled", TrainerSpecialty.CrossFit, Gender.Male),
            ("Nour Adel", TrainerSpecialty.Zumba, Gender.Female)
        }.Select((t, i) => new Trainer
        {
            Name = t.Item1, Specialty = t.Item2, Gender = t.Item3,
            Email = $"trainer{i + 1}@demo.com", Phone = $"010999001{i + 1:00}",
            HireDate = today.AddMonths(-6 - i), DateOfBirth = new DateOnly(1990 + i, 3, 15)
        }).ToArray();
        db.Trainers.AddRange(trainers);

        string[] names =
        {
            "Mohamed Ali", "Mona Samir", "Youssef Tarek", "Salma Hany", "Karim Mostafa", "Hana Sherif",
            "Mahmoud Ezz", "Farah Wael", "Ali Ibrahim", "Laila Ashraf", "Hassan Fathy", "Mariam Gamal"
        };
        var members = names.Select((name, i) => new Member
        {
            Name = name,
            Email = $"member{i + 1}@demo.com",
            Phone = $"011999002{i + 1:00}",
            Gender = i % 2 == 0 ? Gender.Male : Gender.Female,
            DateOfBirth = new DateOnly(1995 + i % 8, 1 + i, 10),
            // Joined recently enough for the plan to be still running.
            JoinDate = today.AddDays(-Math.Min(5 * (i + 1), plans[i % plans.Length].DurationDays - 10))
        }).ToArray();
        db.Members.AddRange(members);

        // Every member has a running membership
        for (var i = 0; i < members.Length; i++)
        {
            var plan = plans[i % plans.Length];
            // The first membership starts on the day the member joined.
            var start = now.AddDays(-(today.DayNumber - members[i].JoinDate.DayNumber));
            db.Memberships.Add(new Membership
            {
                Member = members[i], Plan = plan,
                StartDate = start, EndDate = start.AddDays(plan.DurationDays)
            });
        }

        // Categories: 1 Cardio, 2 Strength Training, 3 Yoga
        TrainingSession NewSession(string title, int day, int hour, int trainer, int category, int capacity)
        {
            var start = Gym.Application.AppClock.Today.AddDays(day).AddHours(hour);
            var session = new TrainingSession
            {
                Description = title, StartDate = start, EndDate = start.AddHours(1),
                Trainer = trainers[trainer], CategoryId = category, Capacity = capacity,
                Hall = category == 2 ? Hall.WeightsHall : category == 3 ? Hall.YogaStudio : Hall.ClassesHall
            };
            db.Sessions.Add(session);
            return session;
        }
        var sessions = new[]
        {
            NewSession("Chest and Back", -1, 18, 0, 2, 15),
            NewSession("Morning Yoga", 1, 9, 1, 3, 12),
            NewSession("CrossFit Basics", 1, 18, 2, 2, 20),
            NewSession("Zumba Party", 2, 17, 3, 1, 25),
            NewSession("Leg Day", 3, 19, 0, 2, 15),
            NewSession("HIIT Cardio", 4, 18, 2, 1, 20),
            NewSession("Evening Stretch", 5, 20, 1, 3, 10)
        };

        // Three bookings per session
        for (var s = 0; s < sessions.Length; s++)
            for (var k = 0; k < 3; k++)
                db.Bookings.Add(new Booking
                {
                    Member = members[(s * 3 + k) % members.Length], Session = sessions[s],
                    BookingDate = now.AddDays(-2), IsAttended = s == 0 && k < 2
                });

        // One save = one transaction: everything is added, or nothing
        await db.SaveChangesAsync();
    }
}
