using Gym.Application.Interfaces;
using Gym.Application.Services;
using Gym.Domain.Entities;
using Gym.Infrastructure.Data;
using Gym.Infrastructure.Repositories;
using Gym.Infrastructure.Seed;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<GymDbContext>(o =>
    o.UseSqlServer(config.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o =>
{
    o.User.RequireUniqueEmail = true;

    // The user name is the email, so every valid email must be accepted.
    o.User.AllowedUserNameCharacters = "";

    o.Password.RequiredLength = 8;
    o.Lockout.MaxFailedAccessAttempts = 5;
})
.AddEntityFrameworkStores<GymDbContext>()
.AddDefaultTokenProviders();

// Deactivating a trainer must end their session on the next request.
builder.Services.Configure<SecurityStampValidatorOptions>(
    o => o.ValidationInterval = TimeSpan.Zero);

// Password links sent by the admin stay valid for three days.
builder.Services.Configure<DataProtectionTokenProviderOptions>(
    o => o.TokenLifespan = TimeSpan.FromDays(3));

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Account/Login";
    o.AccessDeniedPath = "/Account/AccessDenied";
});

var auth = builder.Services.AddAuthentication();

if (!string.IsNullOrEmpty(config["Google:ClientId"]))
{
    auth.AddGoogle(o =>
    {
        o.ClientId = config["Google:ClientId"]!;
        o.ClientSecret = config["Google:ClientSecret"]!;
        // Not mapped by default; needed to trust the email.
        o.ClaimActions.MapJsonKey("email_verified", "email_verified");
        o.ClaimActions.MapJsonKey("email_verified", "verified_email");

        o.Events.OnRemoteFailure = c =>
        {
            c.Response.Redirect("/Account/Login");
            c.HandleResponse();
            return Task.CompletedTask;
        };
    });
}

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<CodeService>();
builder.Services.AddScoped<AdminAccess>();
builder.Services.AddSingleton<IEmailSender, Gym.Infrastructure.SmtpEmailSender>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddScoped<IPersonRepository, PersonRepository>();

builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IMemberService, MemberService>();

builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
builder.Services.AddScoped<ITrainerService, TrainerService>();

builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<IPlanService, PlanService>();

builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
builder.Services.AddScoped<IMembershipService, MembershipService>();

builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<ISessionService, SessionService>();

builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IBookingService, BookingService>();

builder.Services.AddScoped<Gym.Presentaion.Models.PhotoStorage>();

var app = builder.Build();
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedHost | ForwardedHeaders.XForwardedProto
});

using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(scope.ServiceProvider, config);
    await DemoDataSeeder.SeedAsync(scope.ServiceProvider, config);
}

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Home/Error");

// Disabled for now: HTTPS connections to the host are being reset.
// app.UseHttpsRedirection();

// Serves files added while the site is running (uploaded photos).
app.UseStaticFiles();

// Same number and date format whatever the server language is.
app.UseRequestLocalization("en-US");

app.UseRouting();

app.UseAuthentication();

// Ends a temporary admin role on the first request after its time.
app.Use(async (context, next) =>
{
    if (AdminAccess.Expired(context.User))
    {
        var users = context.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
        if (await users.GetUserAsync(context.User) is { } user)
        {
            await context.RequestServices.GetRequiredService<AdminAccess>().RevokeAsync(user.Id);
            var factory = context.RequestServices.GetRequiredService<IUserClaimsPrincipalFactory<ApplicationUser>>();
            context.User = await factory.CreateAsync(user);
        }
    }
    await next();
});

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    "default",
    "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();