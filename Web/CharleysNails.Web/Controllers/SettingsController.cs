namespace CharleysNails.Web.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    public class SettingsController : BaseController
    {
        public IActionResult Index()
        {
            // The view is only a placeholder. Return it again when it has real content. The
            // redirect is temporary, so browsers do not remember it.
            return this.RedirectToAction("Index", "Home");
        }
    }
}
