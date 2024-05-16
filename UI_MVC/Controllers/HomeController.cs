using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class HomeController : Controller
{
    private readonly ISubThemeManager _mgr;
    private readonly IUserInfoManager _userInfoManager;
    private readonly UnitOfWork _uow;
    public HomeController(ISubThemeManager mgr, IUserInfoManager userInfoManager, UnitOfWork uow)
    {
        _mgr = mgr;
        _userInfoManager = userInfoManager;
        _uow = uow;
    }

    public IActionResult Index()
    {
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            return RedirectToAction("Home", "ForumHome");
        }
        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Contact()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Contact(ContactViewModel viewModel)
    {
        if (ModelState.IsValid)
        {
            return RedirectToAction("Index");
        }

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [Authorize(Roles = "begeleider")]
    public IActionResult StopApplication()
    {
        // Controleer of de huidige gebruiker de rol 'begeleider' heeft
        if (User.IsInRole(Constants.BegeleiderRole))
        {
            // Stop de applicatie
            Environment.Exit(0);
            return Ok("Applicatie is gestopt.");
        }
        else
        {
            return Unauthorized("Alleen een begeleider kan de applicatie stoppen.");
        }
    }
}