using IA.BL;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers;

public class BucketController : Controller
{
    private readonly IEmployeeManager _employeeManager;

    public BucketController(IEmployeeManager employeeManager)
    {
        _employeeManager = employeeManager;
    }

    public IActionResult Index(ImagePurpose imagePurpose, int linkObjectId)
    {
        var currentEmployee = _employeeManager.GetEmployeeByName(User.Identity?.Name);
        ViewBag.Company = currentEmployee?.Company.Name;
        return View(new Tuple<ImagePurpose, int>(imagePurpose, linkObjectId));
    }
}