namespace BeautyBooking.Web.ViewModels.Administration
{
    using System.Collections.Generic;

    public class DashboardViewModel
    {
        public List<string> MonthLabels { get; set; } = new List<string>();

        public List<int> AppointmentsByMonth { get; set; } = new List<int>();

        public List<decimal> RevenueByMonth { get; set; } = new List<decimal>();

        public List<string> ServiceLabels { get; set; } = new List<string>();

        public List<int> ServiceCountsByMonth { get; set; } = new List<int>();

        public int PendingAppointmentsCount { get; set; }
    }
}
