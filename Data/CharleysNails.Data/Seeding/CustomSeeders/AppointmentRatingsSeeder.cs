// Data/CharleysNails.Data/Seeding/CustomSeeders/AppointmentRatingsSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding.CustomSeeders.Common;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Seeds sample appointment ratings for completed appointments.
    /// </summary>
    public class AppointmentRatingsSeeder : ISeeder
    {
        private const byte FiveStarRating = 5;
        private const byte FourStarRating = 4;
        private const int MaximumSeededRatings = 20;

        private static readonly string[] ReviewSamples =
        {
            "Fantastic service and very friendly staff.",
            "Loved the results and the salon atmosphere.",
            "Great attention to detail and beautiful nails.",
            "Quick, professional, and relaxing experience.",
            "Excellent service. I will definitely return.",
        };

        /// <inheritdoc/>
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.AppointmentRatings.Any())
            {
                return;
            }

            var completedStatusId = await dbContext.AppointmentStatuses
                .Where(x => x.Name == "Completed")
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (completedStatusId == default)
            {
                throw new InvalidOperationException(
                    "AppointmentRatingsSeeder: completed appointment status not found.");
            }

            var completedAppointments = await dbContext.Appointments
                .Where(x => x.AppointmentStatusId == completedStatusId)
                .OrderBy(x => x.ScheduledFor)
                .Take(MaximumSeededRatings)
                .ToListAsync();

            var ratings = new List<AppointmentRating>();

            for (var index = 0; index < completedAppointments.Count; index++)
            {
                ratings.Add(new AppointmentRating
                {
                    AppointmentId = completedAppointments[index].Id,
                    RatingValue = index % 3 == 0
                        ? FourStarRating
                        : FiveStarRating,
                    ReviewText = ReviewSamples[index % ReviewSamples.Length],
                });
            }

            await dbContext.AppointmentRatings.AddRangeAsync(ratings);
        }
    }
}
