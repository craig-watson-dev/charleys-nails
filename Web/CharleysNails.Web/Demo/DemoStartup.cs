// Web/CharleysNails.Web/Demo/DemoStartup.cs

namespace CharleysNails.Web.Demo
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding;
    using CharleysNails.Web.Helpers;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Prepares the demo's database: applies migrations, then seeds it, wiping it first if the
    /// last reset is too old. <see cref="DemoStartupService"/> runs this at startup and again when
    /// a visitor arrives after the next reset is due. A timer would wake a paused database for nobody.
    /// </summary>
    public static class DemoStartup
    {
        private static readonly TimeSpan ResetInterval = TimeSpan.FromHours(24);

        /// <summary>
        /// Migrates, resets if due, and seeds the demo database.
        /// </summary>
        /// <param name="services">A scoped service provider.</param>
        /// <returns>When the next reset is due (UTC).</returns>
        /// <exception cref="InvalidOperationException">
        /// The database has users but was not created by demo mode, so wiping it could lose real data.
        /// </exception>
        public static async Task<DateTime> RunAsync(IServiceProvider services)
        {
            var dbContext = services.GetRequiredService<ApplicationDbContext>();
            var timeProvider = services.GetRequiredService<TimeProvider>();
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DemoStartup));

            // The tests use the in-memory provider, which has no migrations.
            if (dbContext.Database.IsRelational())
            {
                await dbContext.Database.MigrateAsync();
            }

            var state = await dbContext.DemoStates.SingleOrDefaultAsync();
            if (state == null)
            {
                if (await dbContext.Users.IgnoreQueryFilters().AnyAsync())
                {
                    throw new InvalidOperationException(
                        "DemoMode is on, but this database already has users and was not created by demo mode. " +
                        "Demo mode wipes its database every day, so it refuses to use this one. Point it at an empty database.");
                }

                state = new DemoState();
                dbContext.DemoStates.Add(state);
                await dbContext.SaveChangesAsync();
            }

            var isResetDue = state.LastResetOn == null || timeProvider.GetUtcNow().UtcDateTime - state.LastResetOn > ResetInterval;
            if (isResetDue)
            {
                // Cleared until the reseed finishes, so an interrupted reset is repeated next time.
                state.LastResetOn = null;
                await dbContext.SaveChangesAsync();

                await WipeAsync(dbContext, services.GetRequiredService<IWebHostEnvironment>().WebRootPath);
                logger.LogInformation("Demo data wiped; reseeding.");
            }

            await new ApplicationDbContextSeeder(includeDemoData: true, demoMode: true)
                .SeedAsync(dbContext, services);

            if (isResetDue)
            {
                state = await dbContext.DemoStates.SingleAsync();
                state.LastResetOn = timeProvider.GetUtcNow().UtcDateTime;
                await dbContext.SaveChangesAsync();
            }

            return state.LastResetOn!.Value + ResetInterval;
        }

        private static async Task WipeAsync(ApplicationDbContext dbContext, string webRootPath)
        {
            var services = await dbContext.Services.IgnoreQueryFilters().ToListAsync();
            var salons = await dbContext.Salons.IgnoreQueryFilters().ToListAsync();
            var blogPosts = await dbContext.BlogPosts.IgnoreQueryFilters().ToListAsync();

            var imageUrls = services.Select(x => x.ImageUrl)
                .Concat(salons.Select(x => x.ImageUrl))
                .Concat(blogPosts.Select(x => x.ImageUrl))
                .ToList();

            // Rows that point at others come first, because the foreign keys do not cascade.
            dbContext.RemoveRange(await dbContext.DemoEmails.ToListAsync());
            dbContext.RemoveRange(await dbContext.AppointmentRatings.IgnoreQueryFilters().ToListAsync());
            dbContext.RemoveRange(await dbContext.Appointments.IgnoreQueryFilters().ToListAsync());
            dbContext.RemoveRange(blogPosts);
            dbContext.RemoveRange(await dbContext.UserTokens.ToListAsync());
            dbContext.RemoveRange(await dbContext.UserLogins.ToListAsync());
            dbContext.RemoveRange(await dbContext.UserClaims.ToListAsync());
            dbContext.RemoveRange(await dbContext.UserRoles.ToListAsync());
            dbContext.RemoveRange(await dbContext.RoleClaims.ToListAsync());
            dbContext.RemoveRange(await dbContext.Users.IgnoreQueryFilters().ToListAsync());
            dbContext.RemoveRange(await dbContext.Roles.IgnoreQueryFilters().ToListAsync());
            dbContext.RemoveRange(await dbContext.AppointmentStatuses.IgnoreQueryFilters().ToListAsync());
            dbContext.RemoveRange(services);
            dbContext.RemoveRange(salons);

            // One save, so the wipe is a single transaction.
            await dbContext.SaveChangesAsync();
            dbContext.ChangeTracker.Clear();

            // Only touches files in the uploads folder; the seeded images live elsewhere.
            foreach (var imageUrl in imageUrls)
            {
                UploadedImageStore.TryDelete(webRootPath, imageUrl);
            }
        }
    }
}
