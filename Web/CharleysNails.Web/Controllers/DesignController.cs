namespace CharleysNails.Web.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    public class DesignController : BaseController
    {
        public IActionResult Index()
        {
            return this.View();
        }
    }
}
