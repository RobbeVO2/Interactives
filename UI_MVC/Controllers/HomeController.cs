using IA.BL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class HomeController : Controller
{

    private readonly IQuestionManager _questionManager;
    
    public HomeController(IQuestionManager questionManager)
    {
        _questionManager = questionManager;
    }
    
    
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult RangeQuestion()
    {
        var viewModel = new RangeQuestionViewModel
        {
            QuestionText = "Dit is het leukste vak dat ik ooit heb gevolgd.",
            SelectedValue = 0
        };
        return View(viewModel);
    }

    public IActionResult OpenQuestion(int id)
    {

        var question = _questionManager.GetQuestion(2);
        

        return View(question);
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

    public IActionResult SubmitAnswer()
    {
        throw new NotImplementedException();
    }

    public IActionResult SubmitResponse()
    {
        throw new NotImplementedException();
    }
}