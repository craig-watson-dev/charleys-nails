namespace CharleysNails.Web.Controllers
{
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using CharleysNails.Web.Demo;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Shows the emails the demo would have sent. Exists only in demo mode.
    /// </summary>
    public class DemoOutboxController : BaseController
    {
        private const int EmailsShown = 20;

        private readonly ApplicationDbContext dbContext;
        private readonly DemoOptions demoOptions;

        public DemoOutboxController(ApplicationDbContext dbContext, DemoOptions demoOptions)
        {
            this.dbContext = dbContext;
            this.demoOptions = demoOptions;
        }

        public async Task<IActionResult> Index()
        {
            if (!this.demoOptions.Enabled)
            {
                return this.NotFound();
            }

            var emails = await this.dbContext.DemoEmails
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Take(EmailsShown)
                .ToListAsync();

            return this.View(emails);
        }
    }
}
