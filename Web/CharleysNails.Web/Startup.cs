namespace CharleysNails.Web
{
    using System;
    using System.Security.Claims;
    using System.Threading.RateLimiting;

    using CharleysNails.Data;
    using CharleysNails.Data.Configurations;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Data.Seeding;
    using CharleysNails.Services.Data.Appointments;
    using CharleysNails.Services.Data.Availability;
    using CharleysNails.Services.Data.BlogPosts;
    using CharleysNails.Services.Data.Salons;
    using CharleysNails.Services.Data.Services;
    using CharleysNails.Services.Data.Time;
    using CharleysNails.Services.Messaging;
    using CharleysNails.Services.Messaging.Brevo;
    using CharleysNails.Web.Helpers;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.RateLimiting;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;

    public class Startup
    {
        private readonly IConfiguration configuration;
        private readonly IWebHostEnvironment environment;

        public Startup(IConfiguration configuration, IWebHostEnvironment environment)
        {
            this.configuration = configuration;
            this.environment = environment;
        }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<ApplicationDbContext>(
                options => options.UseSqlServer(this.configuration.GetConnectionString("DefaultConnection")));

            services.AddDefaultIdentity<ApplicationUser>(IdentityOptionsProvider.GetIdentityOptions)
                .AddRoles<ApplicationRole>().AddEntityFrameworkStores<ApplicationDbContext>();

            services.Configure<CookiePolicyOptions>(
                options =>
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
            });

            services.AddSingleton(this.configuration);

            // Data repositories
            services.AddScoped(typeof(IDeletableEntityRepository<>), typeof(EfDeletableEntityRepository<>));
            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

            // Email services
            var brevoApiKey = this.configuration["Brevo:ApiKey"];
            if (string.IsNullOrWhiteSpace(brevoApiKey))
            {
                if (this.environment.IsProduction())
                {
                    throw new InvalidOperationException(
                        "Brevo:ApiKey is required in production. Set it via the Brevo__ApiKey environment variable.");
                }

                Console.Error.WriteLine(
                    "WARNING: Email sending disabled — no Brevo:ApiKey configured. " +
                    "Run: dotnet user-secrets set \"Brevo:ApiKey\" \"xkeysib-...\"");
                services.AddTransient<IEmailService, NullEmailService>();
                services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, NullEmailService>();
            }
            else
            {
                services.Configure<BrevoSettings>(this.configuration.GetSection("Brevo"));
                services.AddHttpClient<BrevoEmailSender>(client => client.Timeout = TimeSpan.FromSeconds(30));
                services.AddTransient<IEmailService>(sp => sp.GetRequiredService<BrevoEmailSender>());
                services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender>(
                    sp => sp.GetRequiredService<BrevoEmailSender>());
            }

            // Application services
            services.AddTransient<IBlogPostsService, BlogPostsService>();
            services.AddTransient<IServicesService, ServicesService>();
            services.AddTransient<ISalonsService, SalonsService>();
            services.AddTransient<IAppointmentsService, AppointmentsService>();
            services.AddSingleton<ISystemClock, PacificClock>();
            services.AddTransient<IAvailabilityService, AvailabilityService>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Seed on startup: reference data in every environment, demo data
            // (seeded accounts, appointments, ratings, blog posts) only in Development.
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                var dbContext = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                new ApplicationDbContextSeeder(includeDemoData: env.IsDevelopment())
                    .SeedAsync(dbContext, serviceScope.ServiceProvider).GetAwaiter().GetResult();
            }

            if (env.IsDevelopment())
            {
                app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseStatusCodePagesWithReExecute("/Home/Error/{0}");
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // Baseline security headers on every response, including static files.
            // A Content-Security-Policy is deliberately not set here: the views rely on
            // inline scripts and several CDNs, so it needs its own pass.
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

                    return System.Threading.Tasks.Task.CompletedTask;
                });

                await next();
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCookiePolicy();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            // After authentication so the booking policy can partition by user.
            app.UseRateLimiter();

            app.UseEndpoints(
                endpoints =>
                    {
                        endpoints.MapControllerRoute("areaRoute", "{area:exists}/{controller=Home}/{action=Index}/{id?}");
                        endpoints.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
                        endpoints.MapRazorPages();
                    });
        }
    }
}
