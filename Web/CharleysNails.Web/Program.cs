using System;
using System.Security.Claims;
using System.Threading.RateLimiting;
using System.Threading.Tasks;

using CharleysNails.Data;
using CharleysNails.Data.Configurations;
using CharleysNails.Data.Models;
using CharleysNails.Data.Repositories;
using CharleysNails.Data.Repositories.Common;
using CharleysNails.Data.Seeding;
using CharleysNails.Services.Data.Appointments;
using CharleysNails.Services.Data.Assistant;
using CharleysNails.Services.Data.Availability;
using CharleysNails.Services.Data.BlogPosts;
using CharleysNails.Services.Data.Salons;
using CharleysNails.Services.Data.Services;
using CharleysNails.Services.Data.Time;
using CharleysNails.Services.Messaging;
using CharleysNails.Services.Messaging.Brevo;
using CharleysNails.Web.Demo;
using CharleysNails.Web.Errors;
using CharleysNails.Web.Helpers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

// Stops startup if demo mode is on without the settings it needs to be safe.
var demo = DemoOptions.FromConfiguration(configuration);
services.AddSingleton(demo);

// Retries cover short outages, such as a paused Azure SQL database waking up.
services.AddApplicationDbContext(configuration.GetConnectionString("DefaultConnection"));

var identity = services.AddDefaultIdentity<ApplicationUser>(IdentityOptionsProvider.GetIdentityOptions)
    .AddRoles<ApplicationRole>().AddEntityFrameworkStores<ApplicationDbContext>();

if (demo.Enabled)
{
    identity.AddUserManager<DemoUserManager>();

    // A reset replaces every user, so sign out cookies from before it promptly.
    services.Configure<SecurityStampValidatorOptions>(options =>
        options.ValidationInterval = TimeSpan.FromMinutes(1));

    // Applies to controllers and Razor Pages.
    services.Configure<MvcOptions>(options =>
    {
        options.Filters.Add<DemoRegistrationFilter>();
        options.Filters.Add<DemoReadOnlyFilter>();
    });

    // Migrates, seeds and resets in the background, because the database may be paused.
    services.TryAddSingleton(TimeProvider.System);
    services.AddSingleton<IDatabaseProbe, SqlServerProbe>();
    services.AddSingleton<DemoDatabase>();
    services.AddHostedService<DemoStartupService>();
}

services.Configure<CookiePolicyOptions>(options =>
{
    options.CheckConsentNeeded = context => true;
    options.MinimumSameSitePolicy = SameSiteMode.Lax;
});

services.Configure<CookieTempDataProviderOptions>(options =>
{
    options.Cookie.IsEssential = true;
});

services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
services.AddRazorPages();

// No checks are registered, so /healthz only says that the app is running.
services.AddHealthChecks();

// Request rate limits. Over-limit requests get 429 with no queueing.
services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy(RateLimitPolicies.Availability, context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = RateLimitPolicies.AvailabilityPermitsPerMinute,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
            }));

    options.AddPolicy(RateLimitPolicies.Booking, context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? context.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = RateLimitPolicies.BookingPermitsPerMinute,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
            }));

    options.AddFixedWindowLimiter(RateLimitPolicies.BookingAssistant, limiter =>
    {
        limiter.PermitLimit = RateLimitPolicies.BookingAssistantPermitsPerMinute;
        limiter.Window = TimeSpan.FromMinutes(1);
        limiter.QueueLimit = 0;
    });

    // The assistant's limit for each visitor. An endpoint can only have one policy, and the global
    // limiter runs before it, so a message rejected here does not count towards the shared limit.
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
    {
        var policy = context.GetEndpoint()?.Metadata.GetMetadata<EnableRateLimitingAttribute>()?.PolicyName;

        if (policy != RateLimitPolicies.BookingAssistant)
        {
            return RateLimitPartition.GetNoLimiter(string.Empty);
        }

        return RateLimitPartition.GetFixedWindowLimiter(
            context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? context.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = RateLimitPolicies.BookingAssistantPermitsPerVisitorPerMinute,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
            });
    });
});

// Data repositories
services.AddScoped(typeof(IDeletableEntityRepository<>), typeof(EfDeletableEntityRepository<>));
services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

// Email services
var brevoApiKey = configuration["Brevo:ApiKey"];
if (demo.Enabled)
{
    // Even with a Brevo key: the demo must never send real email.
    services.AddSingleton<IEmailService, DemoEmailService>();
    services.AddSingleton<IEmailSender, DemoEmailService>();
}
else if (string.IsNullOrWhiteSpace(brevoApiKey))
{
    if (builder.Environment.IsProduction())
    {
        throw new InvalidOperationException(
            "Brevo:ApiKey is required in production. Set it via the Brevo__ApiKey environment variable.");
    }

    Console.Error.WriteLine(
        "WARNING: Email sending disabled — no Brevo:ApiKey configured. " +
        "Run: dotnet user-secrets set \"Brevo:ApiKey\" \"xkeysib-...\"");
    services.AddTransient<IEmailService, NullEmailService>();
    services.AddTransient<IEmailSender, NullEmailService>();
}
else
{
    services.Configure<BrevoSettings>(configuration.GetSection("Brevo"));
    services.AddHttpClient<BrevoEmailSender>(client => client.Timeout = TimeSpan.FromSeconds(30));
    services.AddTransient<IEmailService>(sp => sp.GetRequiredService<BrevoEmailSender>());
    services.AddTransient<IEmailSender>(sp => sp.GetRequiredService<BrevoEmailSender>());
}

// Application services
services.AddTransient<IBlogPostsService, BlogPostsService>();
services.AddTransient<IServicesService, ServicesService>();
services.AddTransient<ISalonsService, SalonsService>();
services.AddTransient<IAppointmentsService, AppointmentsService>();
services.AddSingleton<ISystemClock, PacificClock>();
services.AddTransient<IAvailabilityService, AvailabilityService>();
services.AddBookingAssistant(configuration);

var app = builder.Build();

// Seed on startup: reference data in every environment, demo data
// (seeded accounts, appointments, ratings, blog posts) only in Development and demo mode.
// Demo mode does this in DemoStartupService, and also migrates and resets the data daily.
if (!demo.Enabled)
{
    using var serviceScope = app.Services.CreateScope();
    var dbContext = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await new ApplicationDbContextSeeder(includeDemoData: app.Environment.IsDevelopment())
        .SeedAsync(dbContext, serviceScope.ServiceProvider);
}

if (app.Environment.IsDevelopment())
{
    app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");
    app.UseExceptionHandler(new ExceptionHandlerOptions { ExceptionHandler = ServerErrorPage.CreateHandler() });
    app.UseHsts();
}

// Baseline security headers on every response, including static files.
// A Content-Security-Policy is deliberately not set here: the views rely on
// inline scripts, and on fonts and icons from other sites, so it needs its own pass.
app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        var headers = context.Response.Headers;
        headers["X-Content-Type-Options"] = "nosniff";
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        if (!headers.ContainsKey("X-Frame-Options"))
        {
            headers["X-Frame-Options"] = "SAMEORIGIN";
        }

        return Task.CompletedTask;
    });

    await next();
});

// For an uptime monitor, whose visits keep the free hosting plan from stopping the app. It comes
// before everything that uses the database, so those visits let the database pause, and it
// answers HEAD as well as GET.
app.UseHealthChecks("/healthz");

app.UseHttpsRedirection();
app.UseStaticFiles();

if (demo.Enabled)
{
    // Before anything that needs the database, and after the static files the page uses.
    app.UseMiddleware<DemoWakingMiddleware>();
}

app.UseCookiePolicy();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// After authentication so the booking policy can partition by user.
app.UseRateLimiter();

app.MapControllerRoute("areaRoute", "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

await app.RunAsync();

/// <summary>
/// The application entry point. Declared partial so the integration tests can
/// reference it through <c>WebApplicationFactory&lt;Program&gt;</c>.
/// </summary>
public partial class Program
{
}
