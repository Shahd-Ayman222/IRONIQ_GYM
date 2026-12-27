using Gym.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Gym.Infrastructure.Seed;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "Member", "Trainer" })
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        var email = config["Admin:Email"];
        var password = config["Admin:Password"];
        var log = services.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        // Only for the first run: the owner may change the email later from "My account".
        if ((await users.GetUsersInRoleAsync("Admin")).Count > 0) return;
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            log.LogWarning("No admin account: set Admin:Email and Admin:Password.");
            return;
        }
        if (await users.FindByEmailAsync(email) is not null)
        {
            log.LogWarning("No admin account: {Email} already belongs to another user.", email);
            return;
        }

        var admin = new ApplicationUser { UserName = email, Email = email, FirstName = "Admin" };
        var result = await users.CreateAsync(admin, password);
        if (result.Succeeded) await users.AddToRoleAsync(admin, "Admin");
        else log.LogError("Admin account was not created: {Errors}", string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}
