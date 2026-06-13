namespace BeautyBooking.Web.Areas.Staff.Controllers
{
    using BeautyBooking.Common;
    using BeautyBooking.Web.Controllers;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Authorize(Roles = GlobalConstants.AdministratorRoleName + "," + GlobalConstants.SalonManagerRoleName)]
    [Area("Staff")]
    public class ManagerBaseController : BaseController
    {
    }
}
