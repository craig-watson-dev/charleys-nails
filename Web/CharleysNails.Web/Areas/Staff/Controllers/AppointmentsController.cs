// Web/CharleysNails.Web/Areas/Staff/Controllers/AppointmentsController.cs

namespace CharleysNails.Web.Areas.Staff.Controllers;

using System;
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
    /// <param name="appointmentsService">Service for retrieving and updating appointment data.</param>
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
    /// Displays full details for a single appointment.
    /// </summary>
    /// <param name="id">The id of the appointment to display.</param>
    /// <returns>
    /// The appointment details view, or a 404 if not found.
    /// </returns>
    public async Task<IActionResult> Details(int id)
    {
        var appointment = await this.appointmentsService.GetDetailsByIdAsync(id);

        if (appointment == null)
        {
            return new StatusCodeResult(404);
        }

        return this.View(appointment);
    }

    /// <summary>
    /// Returns the merged customer + appointment detail tile for a single appointment,
    /// rendered as a partial so the Details page can swap it in place without a reload.
    /// </summary>
    /// <param name="id">The id of the appointment to render.</param>
    /// <returns>The rendered detail tile partial, or a 404 if not found.</returns>
    [HttpGet]
    public async Task<IActionResult> DetailsPanel(int id)
    {
        var appointment = await this.appointmentsService.GetDetailsByIdAsync(id);

        if (appointment == null)
        {
            return new StatusCodeResult(404);
        }

        return this.PartialView("_AppointmentDetailsTile", appointment);
    }

    /// <summary>
    /// Changes an appointment's status, enforcing the time-based transition rules in the service.
    /// Returns JSON so the details page can update in place without a reload.
    /// </summary>
    /// <param name="id">The id of the appointment to update.</param>
    /// <param name="statusName">The target status name.</param>
    /// <param name="confirmed">Whether staff answered yes to "Are you sure?".</param>
    /// <returns>
    /// A JSON result indicating success and echoing the new status name, a message for
    /// staff when another booking has taken the appointment's time, or a request to ask
    /// "Are you sure?" when the appointment has ended and the change was not confirmed.
    /// </returns>
    [HttpPost]
    public async Task<IActionResult> SetStatus(int id, string statusName, bool confirmed = false)
    {
        try
        {
            await this.appointmentsService.SetStatusAsync(id, statusName, confirmed);
        }
        catch (SlotTakenException)
        {
            return this.Json(new
            {
                success = false,
                message = "Another booking now has this time, so this appointment can't be confirmed.",
            });
        }
        catch (ConfirmationRequiredException)
        {
            return this.Json(new { success = false, confirm = true });
        }
        catch (InvalidOperationException)
        {
            return this.Json(new { success = false });
        }

        return this.Json(new { success = true, statusName });
    }

    /// <summary>
    /// Returns the appointment history (all appointments, most recent first) for the
    /// customer who booked the given appointment, rendered as the shared table partial.
    /// </summary>
    /// <param name="appointmentId">The appointment whose customer's history to load.</param>
    /// <returns>The rendered history table partial, or 404 if the appointment is unknown.</returns>
    [HttpGet]
    public async Task<IActionResult> CustomerHistory(int appointmentId)
    {
        var userId = await this.appointmentsService.GetOwnerUserIdAsync(appointmentId);
        if (userId == null)
        {
            return this.NotFound();
        }

        var appointments = await this.appointmentsService.GetAllByUserAsync(userId);
        var model = new AppointmentsListViewModel { Appointments = appointments };
        this.ViewData["ShowClientColumn"] = false;
        return this.PartialView("_AppointmentsTableWidget", model);
    }
}
