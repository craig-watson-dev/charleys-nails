// Web/CharleysNails.Web.ViewModels/Administration/DashboardViewModel.cs
namespace CharleysNails.Web.ViewModels.Administration
{
    using System.Collections.Generic;

    /// <summary>
    /// View model containing aggregated dashboard statistics and chart data
    /// for the administration area.
    /// </summary>
    public class DashboardViewModel
    {
        /// <summary>
        /// Gets or sets the monthly appointment totals used by the appointments chart.
        /// </summary>
        public ICollection<int> AppointmentsByMonth { get; set; } = new List<int>();

        /// <summary>
        /// Gets or sets the month labels used by dashboard charts.
        /// </summary>
        public ICollection<string> MonthLabels { get; set; } = new List<string>();

        /// <summary>
        /// Gets or sets the number of appointments this month that the customer did not come to.
        /// </summary>
        public int NoShowsThisMonthCount { get; set; }

        /// <summary>
        /// Gets or sets the total number of pending appointments.
        /// </summary>
        public int PendingAppointmentsCount { get; set; }

        /// <summary>
        /// Gets or sets the monthly revenue totals used by the revenue chart.
        /// </summary>
        public ICollection<decimal> RevenueByMonth { get; set; } = new List<decimal>();

        /// <summary>
        /// Gets or sets the service booking totals used by the services chart.
        /// </summary>
        public ICollection<int> ServiceCountsByMonth { get; set; } = new List<int>();

        /// <summary>
        /// Gets or sets the service labels used by the services chart.
        /// </summary>
        public ICollection<string> ServiceLabels { get; set; } = new List<string>();
    }
}
