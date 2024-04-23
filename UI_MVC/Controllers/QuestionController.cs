using System.Web;
using IA.BL;
using IA.Domain;
using IA.Domain.Question;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using UI_MVC.Models;
using Type = IA.Domain.Question.Type;

namespace UI_MVC.Controllers;

public class QuestionController : Controller
{
    private readonly IQuestionManager _questionManager;
    private readonly ISubThemeManager _subThemeManager;
    private readonly IOptionManager _optionManager;

    public QuestionController(IQuestionManager questionManager, ISubThemeManager subThemeManager, IOptionManager optionManager)
    {
        _questionManager = questionManager;
        _subThemeManager = subThemeManager;
        _optionManager = optionManager;
    }
        
    [HttpGet]
    public IActionResult Question(int id, string user)
    {
        Question question = _questionManager.GetQuestionWithSubThemeAndFlow(id);
        if (question == null)
        {
            return NotFound();
        }
        ViewBag.User = user;
        return View(question);
    }

    public IActionResult ThankYou(string redirectedFlow, string user)
    {
        ViewBag.User = user;
        ViewBag.redirectedFlow = redirectedFlow;
        return View();
    }
    
    [HttpGet]
    public IActionResult AddOptionsToQuestion(int questionId)
    {
        ViewBag.QuestionId = questionId;
        return View();
    }
    
    [HttpPost]
    public IActionResult AddOptionsToQuestion(AddOptionsViewModel model, int questionId)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.QuestionId = questionId;
            return View();
        }
        
        var question = _questionManager.GetQuestion(questionId);
        
        _optionManager.AddOption(model.Text, question);
        
        return RedirectToAction("Details", "SubTheme", new {id = question.SubTheme.Id});
    }
    
    
    
        
    [HttpGet]
    public IActionResult AddQuestion(int subThemeId)
    {
        ViewBag.SubThemeId = subThemeId;
        return View();
    }
    
    
    
    [HttpPost]
    public IActionResult AddQuestion(AddQuestionViewModel model, int subThemeId)
    {
        if (!ModelState.IsValid )
        {
            ViewBag.SubThemeId = subThemeId;
            return View();
        }
        
        var subTheme = _subThemeManager.GetSubTheme(subThemeId);

        var question = new Question
        {
            Content = model.Content,
            Type = model.Type,
            Option = model.Option,
        
        };
        var addedQuestion = _questionManager.AddQuestion(question, subTheme);
        
        return RedirectToAction("Details", "SubTheme", new {id = addedQuestion.SubTheme.Id});
    
    }
    
    /*public IActionResult NextQuestion(int id)
    {
        var question = _questionManager.GetQuestion(id);

        if (question.NextQuestionId != 0)
        {
            return RedirectToAction("Question", _questionManager.GetQuestion(question.NextQuestionId));
        }

        return RedirectToAction("ThankYou", new { redirectedFlow = question.SubTheme.Flow.Name });
    }

    [HttpPost]
    public IActionResult RedirectAction(string redirectedUrl)
    {
        return Redirect(HttpUtility.UrlDecode(redirectedUrl));
    }*/
}
