// Web/BeautyBooking.Web/Areas/Staff/Controllers/StaffBaseController.cs

namespace BeautyBooking.Web.Areas.Staff.Controllers
{
    using BeautyBooking.Data.Common;
    using BeautyBooking.Web.Controllers;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Authorize(Roles = GlobalConstants.AdministratorRoleName + "," + GlobalConstants.SalonManagerRoleName)]
    [Area("Staff")]
    public class StaffBaseController : BaseController
    {
        protected void SetSuccessMessage(string message) => this.TempData["Success"] = message;

        protected void SetFailMessage(string message) => this.TempData["Fail"] = message;

        protected void SetInfoMessage(string message) => this.TempData["Info"] = message;
    }
}
