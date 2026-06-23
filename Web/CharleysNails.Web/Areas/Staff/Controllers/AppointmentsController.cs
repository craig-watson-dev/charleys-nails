// Web/CharleysNails.Web/Areas/Staff/Controllers/AppointmentsController.cs

namespace CharleysNails.Web.Areas.Staff.Controllers;

using System.Threading.Tasks;

using CharleysNails.Services.Data.Appointments;
using CharleysNails.Web.ViewModels.Appointments;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Staff-area controller for viewing and moderating appointments.
/// </summary>
public class AppointmentsController : StaffBaseController
{
    private readonly IAppointmentsService appointmentsService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AppointmentsController"/> class.
    /// </summary>
    /// <param name="appointmentsService">
    /// Service for retrieving and updating appointment data.
    /// </param>
    public AppointmentsController(IAppointmentsService appointmentsService)
    {
        this.appointmentsService = appointmentsService;
    }

    /// <summary>
    /// Displays all appointments for staff review.
    /// </summary>
    /// <returns>
    /// The appointments list view populated with all appointments.
    /// </returns>
    public async Task<IActionResult> Index()
    {
        var viewModel = new AppointmentsListViewModel
        {
            Appointments = await this.appointmentsService.GetAllAsync(),
            Statuses = await this.appointmentsService.GetAllStatusesAsync(),
        };

        return this.View(viewModel);
    }

    /// <summary>
    /// Confirms the given appointment.
    /// </summary>
    /// <param name="id">
    /// The id of the appointment to confirm.
    /// </param>
    /// <returns>
    /// A JSON result indicating whether the operation succeeded.
    /// </returns>
    [HttpPost]
    public async Task<IActionResult> ConfirmAppointment(int id)
    {
        await this.appointmentsService.ConfirmAsync(id);

        return this.Json(new { success = true });
    }

    /// <summary>
    /// Declines the given appointment.
    /// </summary>
    /// <param name="id">
    /// The id of the appointment to decline.
    /// </param>
    /// <returns>
    /// A JSON result indicating whether the operation succeeded.
    /// </returns>
    [HttpPost]
    public async Task<IActionResult> DeclineAppointment(int id)
    {
        await this.appointmentsService.DeclineAsync(id);

        return this.Json(new { success = true });
    }
}
