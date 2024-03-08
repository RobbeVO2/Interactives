using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers;

public class AnswerController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}