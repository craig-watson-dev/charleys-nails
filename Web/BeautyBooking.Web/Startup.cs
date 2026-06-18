namespace BeautyBooking.Web
{
    using System;

    using BeautyBooking.Common;
    using BeautyBooking.Data;
    using BeautyBooking.Data.Common;
    using BeautyBooking.Data.Common.Repositories;
    using BeautyBooking.Data.Models;
    using BeautyBooking.Data.Repositories;
    using BeautyBooking.Data.Seeding;
    using BeautyBooking.Services.Data;
    using BeautyBooking.Services.Data.Appointments;
    using BeautyBooking.Services.Data.Availability;
    using BeautyBooking.Services.Data.BlogPosts;
    using BeautyBooking.Services.Data.Salons;
    using BeautyBooking.Services.Data.SalonServicesServices;
    using BeautyBooking.Services.Data.Services;
    using BeautyBooking.Services.Data.Time;
    using BeautyBooking.Services.Messaging;
    using BeautyBooking.Services.Messaging.Brevo;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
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

            services.AddSingleton(this.configuration);

            // Data repositories
            services.AddScoped(typeof(IDeletableEntityRepository<>), typeof(EfDeletableEntityRepository<>));
            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
            services.AddScoped<IDbQueryRunner, DbQueryRunner>();

            // Application-specific repositories
            services.AddScoped(typeof(IAppRepository<>), typeof(EfAppRepository<>));
            services.AddScoped(typeof(ISoftDeleteRepository<>), typeof(EfSoftDeleteRepository<>));

            // // External Login Setups
            // services.AddAuthentication().AddFacebook(facebookOptions =>
            // {
            //     facebookOptions.AppId = this.configuration["Authentication:Facebook:AppId"];
            //     facebookOptions.AppSecret = this.configuration["Authentication:Facebook:AppSecret"];
            // });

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
                services.AddHttpClient<BrevoEmailSender>();
                services.AddTransient<IEmailService>(sp => sp.GetRequiredService<BrevoEmailSender>());
                services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender>(
                    sp => sp.GetRequiredService<BrevoEmailSender>());
            }

            // Application services
            services.AddTransient<IBlogPostsService, BlogPostsService>();
            services.AddTransient<IServicesService, ServicesService>();
            services.AddTransient<ISalonsService, SalonsService>();
            services.AddTransient<ISalonServicesService, SalonServicesService>();
            services.AddTransient<IAppointmentsService, AppointmentsService>();
            services.AddSingleton<ISystemClock, PacificClock>();
            services.AddTransient<IAvailabilityService, AvailabilityService>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Seed data on application startup
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                var dbContext = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                new ApplicationDbContextSeeder().SeedAsync(dbContext, serviceScope.ServiceProvider).GetAwaiter().GetResult();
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

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCookiePolicy();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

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
