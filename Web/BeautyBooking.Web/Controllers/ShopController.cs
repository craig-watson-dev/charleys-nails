using Microsoft.AspNetCore.Mvc;

namespace BeautyBooking.Web.Controllers
{
    public class ShopController : BaseController
    {
        public IActionResult Index()
        {
            return this.View();
        }
    }
}
