using Microsoft.AspNetCore.Mvc;

namespace BeautyBooking.Web.Controllers
{
    public class SettingsController : BaseController
    {
        public IActionResult Index()
        {
            return this.View();
        }
    }
}
