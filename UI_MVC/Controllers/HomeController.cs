using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Contact()
    {
        return View();
    }

    [HttpPost]
    // ReSharper disable once UnusedParameter.Global
    public IActionResult Contact(ContactViewModel viewModel)
    {
        if (ModelState.IsValid) return RedirectToAction("Index");

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
}