namespace CharleysNails.Web.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    public class ShopController : BaseController
    {
        public IActionResult Index()
        {
            return this.View();
        }
    }
}
