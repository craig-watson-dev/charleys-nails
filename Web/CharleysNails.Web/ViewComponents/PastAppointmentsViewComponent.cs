// Web/CharleysNails.Web/ViewComponents/PastAppointmentsViewComponent.cs
namespace CharleysNails.Web.ViewComponents
{
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Models;
    using CharleysNails.Services.Data.Appointments;
    using CharleysNails.Web.ViewModels.Appointments;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// View component that displays the current user's past appointments.
    /// </summary>
    public class PastAppointmentsViewComponent : ViewComponent
    {
        private readonly IAppointmentsService appointmentsService;
        private readonly UserManager<ApplicationUser> userManager;

        /// <summary>
        /// Initializes a new instance of the
        /// <see cref="PastAppointmentsViewComponent"/> class.
        /// </summary>
        /// <param name="appointmentsService">
        /// The appointments service.
        /// </param>
        /// <param name="userManager">
        /// The ASP.NET Core Identity user manager.
        /// </param>
        public PastAppointmentsViewComponent(
            IAppointmentsService appointmentsService,
            UserManager<ApplicationUser> userManager)
        {
            this.appointmentsService = appointmentsService;
            this.userManager = userManager;
        }

        /// <summary>
        /// Builds the past appointments view component
        /// for the currently authenticated user.
        /// </summary>
        /// <returns>
        /// A rendered past appointments view component.
        /// </returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            // The id comes from the sign-in cookie; no user means nothing to list.
            var userId = this.userManager.GetUserId(this.HttpContext.User);
            var appointments = userId == null
                ? Enumerable.Empty<AppointmentViewModel>()
                : await this.appointmentsService.GetPastByUserAsync(userId);

            var viewModel = new AppointmentsListViewModel
            {
                Appointments = appointments.ToList(),
            };

            return this.View(viewModel);
        }
    }
}
