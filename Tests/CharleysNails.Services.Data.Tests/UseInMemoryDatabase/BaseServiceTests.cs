// Tests/CharleysNails.Services.Data.Tests/UseInMemoryDatabase/BaseServiceTests.cs //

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
    using CharleysNails.Services.Data.Services;
    using CharleysNails.Services.Data.Tests.Fakes;
    using CharleysNails.Services.Data.Time;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Base class for service-layer integration tests using EF InMemory.
    /// </summary>
    public abstract class BaseServiceTests : IDisposable
    {
        private bool disposed;

        protected BaseServiceTests()
        {
            var services = this.SetServices();

            this.ServiceProvider = services.BuildServiceProvider();
            this.DbContext = this.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        }

        protected IServiceProvider ServiceProvider { get; }

        protected ApplicationDbContext DbContext { get; }

        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (this.disposed)
            {
                return;
            }

            if (disposing)
            {
                this.DbContext.Database.EnsureDeleted();
                this.DbContext.Dispose();

                if (this.ServiceProvider is IDisposable disposableServiceProvider)
                {
                    disposableServiceProvider.Dispose();
                }
            }

            this.disposed = true;
        }

        private ServiceCollection SetServices()
        {
            var services = new ServiceCollection();

            services.AddDbContext<ApplicationDbContext>(
                options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

            /*
             * Data repositories.
             */

            services.AddScoped(
                typeof(IDeletableEntityRepository<>),
                typeof(EfDeletableEntityRepository<>));

            services.AddScoped(
                typeof(IRepository<>),
                typeof(EfRepository<>));

            /*
             * Application services.
             */

            services.AddTransient<IBlogPostsService, BlogPostsService>();
            services.AddTransient<IServicesService, ServicesService>();
            services.AddTransient<ISalonsService, SalonsService>();
            services.AddTransient<IAppointmentsService, AppointmentsService>();
            services.AddTransient<IAvailabilityService, AvailabilityService>();

            /*
             * Test clock.
             */

            services.AddSingleton<ISystemClock>(
                new FakeClock(
                    new DateTimeOffset(
                        2026,
                        5,
                        22,
                        0,
                        0,
                        0,
                        TimeSpan.Zero)));

            return services;
        }
    }
}
