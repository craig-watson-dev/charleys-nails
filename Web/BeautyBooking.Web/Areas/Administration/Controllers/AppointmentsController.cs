namespace BeautyBooking.Web.Areas.Administration.Controllers
{
    using System;
    using System.Threading.Tasks;

    using BeautyBooking.Services.Data.Appointments;
    using BeautyBooking.Web.ViewModels.Appointments;

    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;

    public class AppointmentsController : AdministrationController
    {
        private readonly IAppointmentsService appointmentsService;

        public AppointmentsController(
            IAppointmentsService appointmentsService,
            RoleManager<IdentityRole> roleManager,
            UserManager<IdentityUser> userManager)
            : base(roleManager, userManager)
        {
            this.appointmentsService = appointmentsService;
        }

        public async Task<IActionResult> Today(DateOnly? date = null)
        {
            var selectedDate = date ?? DateOnly.FromDateTime(DateTime.Today);
            var viewModel = new TodaysAppointmentsViewModel
            {
                SelectedDate = selectedDate,
                Appointments = await this.appointmentsService.GetForDateAsync(selectedDate),
            };
            return this.View(viewModel);
        }
    }
}