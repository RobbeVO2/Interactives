using IA.BL;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class AnswerController : Controller
{
    private readonly IAnswerManager _answerManager;
    private readonly IQuestionManager _questionManager;
    private readonly UserManager<IdentityUser> _userManager;
    
    public AnswerController(IAnswerManager answerManager, IQuestionManager questionManager, UserManager<IdentityUser> userManager)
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
    public IActionResult AddAnswerToQuestion(int questionId, string answerText)
    {
        string userId = _userManager.GetUserId(User);
        _answerManager.AddAnswerToQuestion(questionId, answerText, userId);
        var question = _questionManager.GetQuestion(questionId);
        if (question.NextQuestionId != 0)
        {
            return RedirectToAction("Question","Question", new { id = question.NextQuestionId });
        }
        
        return RedirectToAction("ThankYou", "Question");
    }
    
  
   
}