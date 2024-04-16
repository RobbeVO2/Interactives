using IA.BL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace IA.UI_MVC.Controllers;

public class HomeController : Controller
{
    private readonly ISubThemeManager _mgr;
    private readonly IUserInfoManager _userInfoManager;
    public HomeController(ISubThemeManager mgr)
    {
        _mgr = mgr;
    }

    public IActionResult Index()
    {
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


    public IActionResult Login()
    {
        return RedirectToPage("/Areas/Identity/Pages/Account/Login");
    }
}