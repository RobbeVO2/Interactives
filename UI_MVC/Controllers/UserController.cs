using IA.DAL.EF;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class UserController : Controller
{
    
    private readonly IaDbContext _context;
    
    public UserController(IaDbContext context)
    {
        _context = context;
    }
    [HttpGet]
    public IActionResult SubmitResponse()
    {
        var viewModel = new UserResponseViewModel();
        return View(viewModel);
    }

    [HttpPost]
    public IActionResult SubmitResponse(UserResponseViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                Tel = model.PhoneNumber
            };
            _context.Users.Add(user);
            _context.SaveChanges();
            
            TempData["SuccessMessage"] = "Je bericht is succesvol verzonden.";
            return RedirectToAction("Confirmation");
        }

        return View(model);
    }

    public IActionResult Confirmation()
    {
        return View();
    }
}