namespace CharleysNails.Web.Areas.Administration.Controllers
{
    using CharleysNails.Data.Common;
    using CharleysNails.Web.Controllers;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;

    [Authorize(Roles = GlobalConstants.AdministratorRoleName)]
    [Area("Administration")]
    public abstract class AdministrationController : BaseController
    {
        protected void SetSuccessMessage(string message) => this.TempData["Success"] = message;

        protected void SetFailMessage(string message) => this.TempData["Fail"] = message;

        protected void SetInfoMessage(string message) => this.TempData["Info"] = message;
    }
}
