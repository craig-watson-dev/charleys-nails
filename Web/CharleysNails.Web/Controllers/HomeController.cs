// Web/CharleysNails.Web/Controllers/HomeController.cs

namespace CharleysNails.Web.Controllers;

using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

using CharleysNails.Services.Data.Services;
using CharleysNails.Web.ViewModels;
using CharleysNails.Web.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Handles requests for the home page, privacy page, and error pages.
/// </summary>
public class HomeController : BaseController
{
    private readonly IServicesService servicesService;

    /// <summary>
    /// Initializes a new instance of the <see cref="HomeController"/> class.
    /// </summary>
    /// <param name="servicesService">
    /// Service for retrieving nail-service data displayed on the home page.
    /// </param>
    public HomeController(IServicesService servicesService)
    {
        this.servicesService = servicesService;
    }

    /// <summary>
    /// Displays the home page with the available services carousel.
    /// </summary>
    /// <returns>
    /// The home page view populated with the available services.
    /// </returns>
    public async Task<IActionResult> Index()
    {
        var viewModel = new IndexViewModel
        {
            AvailableServices =
                (await this.servicesService.GetAvailableServicesAsync()).ToList(),
        };

        return this.View(viewModel);
    }

    /// <summary>
    /// Displays the privacy policy page.
    /// </summary>
    /// <returns>
    /// The privacy policy view.
    /// </returns>
    public IActionResult Privacy()
    {
        return this.View();
    }

    /// <summary>
    /// Displays the 404 Not Found error page.
    /// </summary>
    /// <returns>
    /// The 404 error view.
    /// </returns>
    [Route("/Home/Error/404")]
    public IActionResult Error404()
    {
        return this.View();
    }

    /// <summary>
    /// Displays a generic error page for the given HTTP status code.
    /// </summary>
    /// <param name="code">
    /// The HTTP status code that triggered the error page.
    /// </param>
    /// <returns>
    /// The generic error view.
    /// </returns>
    [Route("/Home/Error/{code:int}")]
    public IActionResult Error(int code)
    {
        return this.View();
    }

    /// <summary>
    /// Displays the general error page with the current request identifier.
    /// </summary>
    /// <returns>
    /// The general error view populated with diagnostic information.
    /// </returns>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(
            new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier,
            });
    }
}
