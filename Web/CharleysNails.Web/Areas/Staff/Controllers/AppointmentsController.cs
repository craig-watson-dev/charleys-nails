//namespace CharleysNails.Web.Areas.Staff.Controllers
//{
//    using System.Threading.Tasks;

//    using CharleysNails.Services.Data.Appointments;
//    using CharleysNails.Services.Data.Salons;
//    using Microsoft.AspNetCore.Mvc;

//    public class AppointmentsController : StaffBaseController
//    {
//        private readonly ISalonsService salonsService;
//        private readonly IAppointmentsService appointmentsService;

//        public AppointmentsController(
//            ISalonsService salonsService,
//            IAppointmentsService appointmentsService)
//        {
//            this.salonsService = salonsService;
//            this.appointmentsService = appointmentsService;
//        }

//        public async Task<IActionResult> Index()
//        {
//            var salonId = await this.salonsService.GetSingleIdAsync();
//            if (salonId == null)
//            {
//                return new StatusCodeResult(404);
//            }

//            this.ViewData["Appointments"] = await this.appointmentsService.GetAllBySalonAsync(salonId);
//            this.ViewData["SalonId"] = salonId;
//            return this.View();
//        }

//        [HttpPost]
//        public async Task<IActionResult> ConfirmAppointment(string id, string salonId)
//        {
//            await this.appointmentsService.ConfirmAsync(id);
//            return this.Json(new { success = true });
//        }

//        [HttpPost]
//        public async Task<IActionResult> DeclineAppointment(string id, string salonId)
//        {
//            await this.appointmentsService.DeclineAsync(id);
//            return this.Json(new { success = true });
//        }
//    }
//}
