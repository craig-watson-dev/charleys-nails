// Tests/CharleysNails.Services.Data.Tests/UseInMemoryDatabase/DashboardDataTests.cs //

namespace CharleysNails.Services.Data.Tests.UseInMemoryDatabase
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Appointments;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// The staff dashboard counts appointments and revenue for the last 12 months.
    /// The test clock is fixed at 22 May 2026, so "this month" is May 2026.
    /// </summary>
    public class DashboardDataTests : BaseServiceTests
    {
        private static readonly DateTimeOffset ThisMonth = new(2026, 5, 10, 17, 0, 0, TimeSpan.Zero);
        private static readonly DateTimeOffset LastMonth = new(2026, 4, 10, 17, 0, 0, TimeSpan.Zero);

        private readonly Dictionary<string, int> statusIds = new();

        private IAppointmentsService Service =>
            this.ServiceProvider.GetRequiredService<IAppointmentsService>();

        [Fact]
        public async Task CompletedAppointmentsCountTowardsTotalsAndRevenue()
        {
            await this.SeedStatusesAndServiceAsync();
            await this.AddAppointmentAsync(GlobalConstants.AppointmentStatuses.Confirmed, ThisMonth, 40m);
            await this.AddAppointmentAsync(GlobalConstants.AppointmentStatuses.Completed, ThisMonth, 60m);
            await this.AddAppointmentAsync(GlobalConstants.AppointmentStatuses.Completed, LastMonth, 55m);

            var dashboard = await this.Service.GetDashboardDataAsync();

            Assert.Equal(12, dashboard.AppointmentsByMonth.Count);
            Assert.Equal("May 2026", dashboard.MonthLabels.Last());

            // This month: one confirmed booking and one completed visit.
            Assert.Equal(2, dashboard.AppointmentsByMonth.Last());
            Assert.Equal(100m, dashboard.RevenueByMonth.Last());

            // Last month: a completed visit only.
            Assert.Equal(1, dashboard.AppointmentsByMonth.ElementAt(10));
            Assert.Equal(55m, dashboard.RevenueByMonth.ElementAt(10));

            Assert.Equal(3, dashboard.AppointmentsByMonth.Sum());
            Assert.Equal(155m, dashboard.RevenueByMonth.Sum());
        }

        [Fact]
        public async Task NoShowsCountAsAppointmentsButNotAsRevenue()
        {
            await this.SeedStatusesAndServiceAsync();
            await this.AddAppointmentAsync(GlobalConstants.AppointmentStatuses.Completed, ThisMonth, 60m);
            await this.AddAppointmentAsync(GlobalConstants.AppointmentStatuses.NoShow, ThisMonth, 40m);
            await this.AddAppointmentAsync(GlobalConstants.AppointmentStatuses.NoShow, LastMonth, 40m);

            var dashboard = await this.Service.GetDashboardDataAsync();

            Assert.Equal(1, dashboard.NoShowsThisMonthCount);
            Assert.Equal(2, dashboard.AppointmentsByMonth.Last());
            Assert.Equal(60m, dashboard.RevenueByMonth.Last());
            Assert.Equal(3, dashboard.AppointmentsByMonth.Sum());
            Assert.Equal(60m, dashboard.RevenueByMonth.Sum());
        }

        [Theory]
        [InlineData(GlobalConstants.AppointmentStatuses.Pending)]
        [InlineData(GlobalConstants.AppointmentStatuses.Declined)]
        [InlineData(GlobalConstants.AppointmentStatuses.Cancelled)]
        public async Task OtherStatusesDoNotCountTowardsTotalsOrRevenue(string statusName)
        {
            await this.SeedStatusesAndServiceAsync();
            await this.AddAppointmentAsync(statusName, ThisMonth, 40m);

            var dashboard = await this.Service.GetDashboardDataAsync();

            Assert.Equal(0, dashboard.AppointmentsByMonth.Sum());
            Assert.Equal(0m, dashboard.RevenueByMonth.Sum());
        }

        [Fact]
        public async Task AppointmentsOutsideTheLastTwelveMonthsAreNotCounted()
        {
            await this.SeedStatusesAndServiceAsync();

            // The window is June 2025 to May 2026 inclusive.
            await this.AddAppointmentAsync(
                GlobalConstants.AppointmentStatuses.Completed,
                new DateTimeOffset(2025, 5, 31, 17, 0, 0, TimeSpan.Zero),
                40m);
            await this.AddAppointmentAsync(
                GlobalConstants.AppointmentStatuses.Confirmed,
                new DateTimeOffset(2026, 6, 1, 17, 0, 0, TimeSpan.Zero),
                40m);
            await this.AddAppointmentAsync(
                GlobalConstants.AppointmentStatuses.Completed,
                new DateTimeOffset(2025, 6, 1, 17, 0, 0, TimeSpan.Zero),
                70m);

            var dashboard = await this.Service.GetDashboardDataAsync();

            Assert.Equal(1, dashboard.AppointmentsByMonth.Sum());
            Assert.Equal(1, dashboard.AppointmentsByMonth.First());
            Assert.Equal(70m, dashboard.RevenueByMonth.First());
        }

        private async Task SeedStatusesAndServiceAsync()
        {
            var names = new[]
            {
                GlobalConstants.AppointmentStatuses.Pending,
                GlobalConstants.AppointmentStatuses.Confirmed,
                GlobalConstants.AppointmentStatuses.Declined,
                GlobalConstants.AppointmentStatuses.Cancelled,
                GlobalConstants.AppointmentStatuses.Completed,
                GlobalConstants.AppointmentStatuses.NoShow,
            };

            for (var i = 0; i < names.Length; i++)
            {
                var status = new AppointmentStatus { Name = names[i], Description = names[i], DisplayOrder = i + 1 };
                await this.DbContext.AppointmentStatuses.AddAsync(status);
                await this.DbContext.SaveChangesAsync();
                this.statusIds[names[i]] = status.Id;
            }

            await this.DbContext.Services.AddAsync(
                new Service { Id = 1, Name = "Test Service", Description = "Test", DurationMinutes = 60, Price = 55m, IsAvailable = true });
            await this.DbContext.SaveChangesAsync();
        }

        private async Task AddAppointmentAsync(string statusName, DateTimeOffset scheduledFor, decimal price)
        {
            await this.DbContext.Appointments.AddAsync(new Appointment
            {
                UserId = Guid.NewGuid().ToString(),
                ServiceId = 1,
                ScheduledFor = scheduledFor,
                PriceAtBooking = price,
                AppointmentStatusId = this.statusIds[statusName],
            });
            await this.DbContext.SaveChangesAsync();
        }
    }
}
