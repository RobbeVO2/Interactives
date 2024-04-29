using IA.BL;
using Microsoft.AspNetCore.Identity;
using IA.DAL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class HomeController : Controller
{
    private readonly ISubThemeManager _mgr;
    private readonly IUserInfoManager _userInfoManager;
    private readonly UnitOfWork _uow;
    private readonly IParticipantManager _participantManager;
    
    public HomeController(ISubThemeManager mgr, IUserInfoManager userInfoManager, IParticipantManager participantManager, UnitOfWork uow)
    {
        _mgr = mgr;
        _userInfoManager = userInfoManager;
        _uow = uow;
        _participantManager = participantManager;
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

   
}