using IA.BL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class AnswerController : Controller
{
    private readonly IAnswerManager _answerManager;
    private readonly IQuestionManager _questionManager;
    
    public AnswerController(IAnswerManager answerManager, IQuestionManager questionManager)
    {
        _answerManager = answerManager;
        _questionManager = questionManager;
    }
   
    public IActionResult Index()
    {
        return View();
    }
    
    
    [HttpPost]
    public IActionResult AddAnswerToQuestion(int questionId, string answerText)
    {
        _answerManager.AddAnswerToQuestion(questionId, answerText);
        var question = _questionManager.GetQuestion(questionId);
        if (question.NextQuestionId != 0)
        {
            return RedirectToAction("Question","Question", new { id = question.NextQuestionId });
        }
        
        return RedirectToAction("ThankYou", "Question");
    }
    
    [HttpPost]
    public IActionResult AddAnswerToMultipleChoiceQuestion(int questionId, int answerId)
    {
        _answerManager.AddAnswerToMultipleChoiceQuestion(questionId, answerId);
        return Ok();
    }
   
}