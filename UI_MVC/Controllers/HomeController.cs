using IA.BL;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class HomeController : Controller
{
    private readonly ISubThemeManager _mgr;
    private readonly IUserInfoManager _userInfoManager;
    private readonly IUserManager _userManager;
    public HomeController(ISubThemeManager mgr, IUserInfoManager userInfoManager, IUserManager userManager)
    {
        _mgr = mgr;
        _userInfoManager = userInfoManager;
        _userManager = userManager;
    }

    public IActionResult Index(string dummyUser)
    {
        _userManager.DeleteUser(_userManager.GetUserByName(dummyUser));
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

   
}