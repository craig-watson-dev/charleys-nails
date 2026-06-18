namespace BeautyBooking.Web.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    public class SettingsController : BaseController
    {
        public IActionResult Index()
        {
            return this.View();
        }
    }
}
