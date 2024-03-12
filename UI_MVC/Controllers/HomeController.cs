using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class HomeController : Controller
{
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

    public IActionResult OpenQuestion()
    {
        var viewModel = new OpenQuestionViewModel
        {
            Id = 1,
            QuestionText = "What is the capital of the Netherlands?",
            AnswerText = ""
        };

        return View(viewModel);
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