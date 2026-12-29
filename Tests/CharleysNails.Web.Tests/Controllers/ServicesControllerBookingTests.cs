// Tests/CharleysNails.Web.Tests/Controllers/ServicesControllerBookingTests.cs

namespace CharleysNails.Web.Tests.Controllers
{
    using System;
    using System.Linq;
    using System.Security.Claims;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Repositories;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Services.Data.Appointments;
    using CharleysNails.Services.Data.Availability;
    using CharleysNails.Services.Data.Salons;
    using CharleysNails.Services.Data.Services;
    using CharleysNails.Services.Data.Time;
    using CharleysNails.Services.Messaging;
    using CharleysNails.Web.Controllers;
    using CharleysNails.Web.Tests.Fakes;
    using CharleysNails.Web.ViewModels.Appointments;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Abstractions;
    using Microsoft.AspNetCore.Mvc.Routing;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using Microsoft.AspNetCore.Routing;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Xunit;

    /// <summary>
    /// Verifies that a successful booking sends the confirmation email (Phase 1 chunk 1.5)
    /// and that an email failure never breaks the booking itself.
    /// </summary>
    public sealed class ServicesControllerBookingTests : IDisposable
    {
        private const string SalonName = "Charley's Nails Test Salon";
        private const string ServiceName = "Manicure";

        // Friday 22 May 2026, midnight (fake-UTC). Monday 25 May is bookable.
        private static readonly DateTimeOffset Now = new(2026, 5, 22, 0, 0, 0, TimeSpan.Zero);

        private readonly ServiceProvider provider;
        private readonly IServiceScope scope;

        public ServicesControllerBookingTests()
        {
            var services = new ServiceCollection();

            // One database name for the whole fixture, so every scope sees the same data.
            var databaseName = Guid.NewGuid().ToString();

            services.AddLogging();
            services.AddDbContext<ApplicationDbContext>(
                options => options.UseInMemoryDatabase(databaseName));
            services.AddIdentityCore<ApplicationUser>()
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            services.AddScoped(typeof(IDeletableEntityRepository<>), typeof(EfDeletableEntityRepository<>));
            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

            services.AddTransient<IServicesService, ServicesService>();
            services.AddTransient<ISalonsService, SalonsService>();
            services.AddTransient<IAppointmentsService, AppointmentsService>();
            services.AddTransient<IAvailabilityService, AvailabilityService>();
            services.AddSingleton<ISystemClock>(new FakeClock(Now));

            this.provider = services.BuildServiceProvider();
            this.scope = this.provider.CreateScope();
        }

        private ApplicationDbContext DbContext
            => this.scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        [Fact]
        public async Task BookAppointmentShouldSendOneConfirmationEmail()
        {
            var (userId, serviceId) = await this.SeedAsync();
            var email = new CapturingEmailService();
            var controller = this.CreateController(email, userId);

            var result = await controller.BookAppointment(ValidInput(serviceId));

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Details", redirect.ActionName);

            var sent = Assert.Single(email.BookingConfirmations);
            Assert.Equal("customer@example.com", sent.Email);
            Assert.Equal(ServiceName, sent.ServiceName);
            Assert.Equal(SalonName, sent.SalonName);

            // Fake-UTC wall-clock time is passed through unchanged (Phase 1 convention).
            Assert.Equal(new DateTime(2026, 5, 25, 16, 0, 0), sent.ScheduledFor);
        }

        [Fact]
        public async Task BookAppointmentShouldStillSucceedWhenEmailFails()
        {
            var (userId, serviceId) = await this.SeedAsync();
            var controller = this.CreateController(new CapturingEmailService(throwOnBookingConfirmation: true), userId);

            var result = await controller.BookAppointment(ValidInput(serviceId));

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Details", redirect.ActionName);
            Assert.Equal(1, await this.DbContext.Appointments.CountAsync());
        }

        [Fact]
        public async Task SimultaneousBookingsForTheSameSlotShouldCreateOnlyOneAppointment()
        {
            const int Attempts = 12;
            var (userId, serviceId) = await this.SeedAsync();

            // Each attempt gets its own scope (its own DbContext), like separate web requests,
            // and its own thread so the availability check and the insert can interleave.
            var attempts = Enumerable.Range(0, Attempts).Select(_ => Task.Run(async () =>
            {
                using var requestScope = this.provider.CreateScope();
                var controller = this.CreateController(
                    new CapturingEmailService(),
                    userId,
                    requestScope.ServiceProvider);

                return await controller.BookAppointment(ValidInput(serviceId));
            }));

            var results = await Task.WhenAll(attempts);

            var booked = results
                .OfType<RedirectToActionResult>()
                .Count(r => r.ActionName == "Details");

            Assert.Equal(1, booked);
            Assert.Equal(1, await this.DbContext.Appointments.CountAsync());
        }

        public void Dispose()
        {
            this.scope.Dispose();
            this.provider.Dispose();
        }

        private static AppointmentInputModel ValidInput(int serviceId)
            => new AppointmentInputModel
            {
                ServiceId = serviceId,
                Date = "25-05-2026",
                Time = "4:00 PM",
                HasNailArt = false,
            };

        private ServicesController CreateController(
            IEmailService emailService,
            string userId,
            IServiceProvider? serviceProvider = null)
        {
            var sp = serviceProvider ?? this.scope.ServiceProvider;

            var httpContext = new DefaultHttpContext
            {
                RequestServices = sp,
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, userId) },
                    "Test")),
            };

            return new ServicesController(
                sp.GetRequiredService<IServicesService>(),
                sp.GetRequiredService<IAppointmentsService>(),
                sp.GetRequiredService<IAvailabilityService>(),
                sp.GetRequiredService<UserManager<ApplicationUser>>(),
                sp.GetRequiredService<ISalonsService>(),
                emailService,
                sp.GetRequiredService<ILogger<ServicesController>>())
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext },
                TempData = new TempDataDictionary(httpContext, new InMemoryTempDataProvider()),

                // RedirectToAction reads Controller.Url; supply one directly instead of MVC's factory.
                Url = new UrlHelper(new ActionContext(httpContext, new RouteData(), new ActionDescriptor())),
            };
        }

        private async Task<(string UserId, int ServiceId)> SeedAsync()
        {
            var db = this.DbContext;

            await db.AppointmentStatuses.AddRangeAsync(
                new[]
                {
                    GlobalConstants.AppointmentStatuses.Pending,
                    GlobalConstants.AppointmentStatuses.Confirmed,
                    GlobalConstants.AppointmentStatuses.Declined,
                    GlobalConstants.AppointmentStatuses.Cancelled,
                    GlobalConstants.AppointmentStatuses.Completed,
                }.Select(name => new AppointmentStatus { Name = name }));

            var service = new Service
            {
                Name = ServiceName,
                Description = "Test",
                DurationMinutes = 30,
                Price = 40.00m,
                IsAvailable = true,
            };

            await db.Services.AddAsync(service);
            await db.Salons.AddAsync(new Salon { Name = SalonName });

            var user = new ApplicationUser
            {
                UserName = "customer@example.com",
                Email = "customer@example.com",
                FirstName = "Casey",
            };

            await db.Users.AddAsync(user);
            await db.SaveChangesAsync();

            return (user.Id, service.Id);
        }
    }
}
