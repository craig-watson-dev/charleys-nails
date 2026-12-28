// Data/CharleysNails.Data/Seeding/AppointmentStatusesSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding.Common;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Seeds the default appointment workflow statuses used by the application.
    /// </summary>
    public class AppointmentStatusesSeeder : ISeeder
    {
        /// <inheritdoc/>
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            var statuses = new AppointmentStatus[]
            {
                new AppointmentStatus
                {
                    Description = "The appointment has been requested and is awaiting confirmation.",
                    DisplayOrder = 1,
                    IsTerminalStatus = false,
                    Name = GlobalConstants.AppointmentStatuses.Pending,
                },
                new AppointmentStatus
                {
                    Description = "The appointment has been confirmed by the salon.",
                    DisplayOrder = 2,
                    IsTerminalStatus = false,
                    Name = GlobalConstants.AppointmentStatuses.Confirmed,
                },
                new AppointmentStatus
                {
                    Description = "The appointment was declined by the salon.",
                    DisplayOrder = 3,
                    IsTerminalStatus = true,
                    Name = GlobalConstants.AppointmentStatuses.Declined,
                },
                new AppointmentStatus
                {
                    Description = "The appointment was cancelled.",
                    DisplayOrder = 4,
                    IsTerminalStatus = true,
                    Name = GlobalConstants.AppointmentStatuses.Cancelled,
                },
                new AppointmentStatus
                {
                    Description = "The appointment has been completed successfully.",
                    DisplayOrder = 5,
                    IsTerminalStatus = true,
                    Name = GlobalConstants.AppointmentStatuses.Completed,
                },
                new AppointmentStatus
                {
                    Description = "The customer did not come to the appointment.",
                    DisplayOrder = 6,
                    IsTerminalStatus = true,
                    Name = GlobalConstants.AppointmentStatuses.NoShow,
                },
            };

            // Only the missing ones, so a status added later also reaches existing databases.
            var existingNames = await dbContext.AppointmentStatuses.Select(x => x.Name).ToListAsync();
            await dbContext.AppointmentStatuses.AddRangeAsync(statuses.Where(x => !existingNames.Contains(x.Name)));
        }
    }
}
