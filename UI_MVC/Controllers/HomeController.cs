using IA.BL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class HomeController : Controller
{
    private readonly ISubThemeManager _mgr;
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

    public IActionResult UserResponse()
    {
        var viewModel = new UserResponseViewModel
        {
            Name = "",
            Email = "",
            PhoneNumber = ""
        };
        
        return View(viewModel);
    }
}