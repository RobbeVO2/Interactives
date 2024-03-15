using IA.BL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class AnswerController : Controller
{
    private readonly IAnswerManager _answerManager;
    
    public AnswerController(IAnswerManager answerManager)
    {
        _answerManager = answerManager;
    }
    // GET
    public IActionResult Index()
    {
        return View();
    }
    
    
    [HttpPost]
    public IActionResult AddAnswerToOpenQuestion(int questionId, string answerText)
    {
        _answerManager.AddAnswerToOpenQuestion(questionId, answerText);
        return Ok();
    }
   
}