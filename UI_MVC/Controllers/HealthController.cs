using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers;

[Route("health")]
public class HealthController : Controller
{
    // GET
    public IActionResult Index()
    {
        return Content("Healthy", "text/plain");
    }
}