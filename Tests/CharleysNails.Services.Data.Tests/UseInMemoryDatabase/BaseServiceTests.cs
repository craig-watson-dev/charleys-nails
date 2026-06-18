namespace CharleysNails.Services.Data.Tests.UseInMemoryDatabase
{
    using System;

    using CharleysNails.Data;
    using CharleysNails.Data.Repositories;
    using CharleysNails.Data.Repositories.Common;
    using CharleysNails.Services.Data.Appointments;
    using CharleysNails.Services.Data.Availability;
    using CharleysNails.Services.Data.BlogPosts;
    using CharleysNails.Services.Data.Salons;
    using CharleysNails.Services.Data.SalonServicesServices;
    using CharleysNails.Services.Data.Services;
    using CharleysNails.Services.Data.Tests.Fakes;
    using CharleysNails.Services.Data.Time;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;

    public abstract class BaseServiceTests : IDisposable
    {
        protected BaseServiceTests()
        {
            var services = this.SetServices();

            this.ServiceProvider = services.BuildServiceProvider();
            this.DbContext = this.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        }

        protected IServiceProvider ServiceProvider { get; set; }

        protected ApplicationDbContext DbContext { get; set; }

        public void Dispose()
        {
            this.DbContext.Database.EnsureDeleted();
            this.SetServices();
        }

        private ServiceCollection SetServices()
        {
            var services = new ServiceCollection();

            services.AddDbContext<ApplicationDbContext>(
                options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

            // Data repositories
            services.AddScoped(typeof(IDeletableEntityRepository<>), typeof(EfDeletableEntityRepository<>));
            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

            // Application services
            services.AddTransient<IBlogPostsService, BlogPostsService>();
            services.AddTransient<IServicesService, ServicesService>();
            services.AddTransient<ISalonsService, SalonsService>();
            services.AddTransient<ISalonServicesService, SalonServicesService>();
            services.AddTransient<IAppointmentsService, AppointmentsService>();
            services.AddSingleton<ISystemClock>(new FakeClock(new DateTimeOffset(2026, 5, 22, 0, 0, 0, TimeSpan.Zero)));
            services.AddTransient<IAvailabilityService, AvailabilityService>();

            return services;
        }
    }
}
