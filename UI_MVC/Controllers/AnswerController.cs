using System.ComponentModel.DataAnnotations;
using IA.BL;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class AnswerController : Controller
{
    private readonly IAnswerManager _answerManager;
    private readonly IQuestionManager _questionManager;
    private readonly IUserManager _userManager;
    
    public AnswerController(IAnswerManager answerManager, IQuestionManager questionManager, IUserManager userManager)
    {
        _answerManager = answerManager;
        _questionManager = questionManager;
        _userManager = userManager;
    }
   
    public IActionResult Index()
    {
        return View();
    }
    
    
    [HttpPost]
    public IActionResult AddAnswerToQuestion(int questionId, string answerText, string user)
    {
        var question = _questionManager.GetQuestion(questionId);
        try
        {
            _answerManager.AddAnswerToQuestion(questionId, answerText, _userManager.GetUserByName(user));
            if (question.NextQuestionId != 0)
            {
                return RedirectToAction("Question","Question", new { id = question.NextQuestionId, user = user});
            }
        }
        catch (ValidationException e)
        {
            Console.WriteLine(e);
            if (question.NextQuestionId != 0)
            {
                return RedirectToAction("Question","Question", new { id = question.Id, user = user});
            }
        }
        return RedirectToAction("ThankYou", "Question", new { redirectedFlow = question.Subtheme.Flow.Name, user = user });
    }
}