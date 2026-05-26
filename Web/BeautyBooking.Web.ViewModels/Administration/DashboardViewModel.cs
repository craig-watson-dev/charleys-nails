namespace BeautyBooking.Web.ViewModels.Administration
{
    using System.Collections.Generic;

    public class DashboardViewModel
    {
        public List<string> MonthLabels { get; set; } = new();

        public List<int> AppointmentsByMonth { get; set; } = new();

        public List<decimal> RevenueByMonth { get; set; } = new();

        public List<string> ServiceLabels { get; set; } = new();

        public List<int> ServiceCountsByMonth { get; set; } = new();

        public int PendingAppointmentsCount { get; set; }
    }
}
