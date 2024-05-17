using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers;

public class BucketController : Controller
{
    
    

    public IActionResult Index()
    {
        return View();
    }
}