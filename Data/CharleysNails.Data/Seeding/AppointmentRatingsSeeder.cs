// Data/CharleysNails.Data/Seeding/AppointmentRatingsSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding.Common;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Seeds sample appointment ratings for completed appointments and rolls the
    /// resulting scores up into each service's cached AverageRating and ReviewCount.
    /// </summary>
    public class AppointmentRatingsSeeder : ISeeder
    {
        private const byte FiveStarRating = 5;
        private const byte FourStarRating = 4;
        private const int MaximumSeededRatings = 20;
        private const int AverageRatingDecimalPlaces = 2;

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
                .Where(x => x.Name == GlobalConstants.AppointmentStatuses.Completed)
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

            RollUpServiceRatingAggregates(completedAppointments, ratings, dbContext);
        }

        /// <summary>
        /// Rolls the seeded ratings up into each service's cached AverageRating and
        /// ReviewCount, grouping by the service each rated appointment was booked for.
        /// </summary>
        /// <param name="ratedAppointments">The appointments that received a rating.</param>
        /// <param name="ratings">The ratings created for those appointments.</param>
        /// <param name="dbContext">The application database context.</param>
        private static void RollUpServiceRatingAggregates(
            List<Appointment> ratedAppointments,
            List<AppointmentRating> ratings,
            ApplicationDbContext dbContext)
        {
            var serviceIdByAppointmentId = ratedAppointments
                .ToDictionary(x => x.Id, x => x.ServiceId);

            var aggregatesByServiceId = ratings
                .GroupBy(r => serviceIdByAppointmentId[r.AppointmentId])
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        ReviewCount = g.Count(),
                        AverageRating = Math.Round(
                            (decimal)g.Average(r => r.RatingValue),
                            AverageRatingDecimalPlaces),
                    });

            foreach (var service in dbContext.Services)
            {
                if (aggregatesByServiceId.TryGetValue(service.Id, out var aggregate))
                {
                    service.AverageRating = aggregate.AverageRating;
                    service.ReviewCount = aggregate.ReviewCount;
                }
            }
        }
    }
}
