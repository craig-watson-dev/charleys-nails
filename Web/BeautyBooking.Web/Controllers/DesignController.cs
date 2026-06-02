using Microsoft.AspNetCore.Mvc;

namespace BeautyBooking.Web.Controllers
{
    public class DesignController : BaseController
    {
        public IActionResult Index()
        {
            return this.View();
        }
    }
}
