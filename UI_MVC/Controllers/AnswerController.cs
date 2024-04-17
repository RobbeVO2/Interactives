using System.ComponentModel.DataAnnotations;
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
        var question = _questionManager.GetQuestion(questionId);
        try
        {
            _answerManager.AddAnswerToQuestion(questionId, answerText);
            if (question.NextQuestionId != 0)
            {
                return RedirectToAction("Question","Question", new { id = question.NextQuestionId });
            }
        }
        catch (ValidationException e)
        {
            Console.WriteLine(e);
            if (question.NextQuestionId != 0)
            {
                return RedirectToAction("Question","Question", new { id = question.Id });
            }
        }
        return RedirectToAction("ThankYou", "Question", new { redirectedFlow = question.Subtheme.Flow.Name });
    }
}