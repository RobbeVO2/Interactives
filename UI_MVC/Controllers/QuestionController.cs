using System.Web;
using System.ComponentModel.DataAnnotations;
using IA.BL;
using IA.DAL;
using IA.Domain;
using IA.Domain.Question;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using UI_MVC.Models;
using Type = IA.Domain.Question.Type;

namespace UI_MVC.Controllers
{
    public class QuestionController : Controller
    {
        private readonly IQuestionManager _questionManager;
        private readonly ISubThemeManager _subThemeManager;
        private readonly INoteManager _noteManager;
        private readonly IOptionManager _optionManager;

        public QuestionController(IQuestionManager questionManager, ISubThemeManager subThemeManager, INoteManager noteManager, IOptionManager optionManager)
        {
            _questionManager = questionManager;
            _subThemeManager = subThemeManager;
            _noteManager = noteManager;
            _optionManager = optionManager;
        }

        public IActionResult Question(int id)
        {
            Question question = _questionManager.GetQuestionWithSubthemeAndFlow(id);
            if (question == null)
            {
                return NotFound();
            }
            ViewBag.Question = question;
            return View(new Tuple<Question, IA.Domain.Note>(question, new IA.Domain.Note()));
        }

        public IActionResult ThankYou(string redirectedFlow)
        {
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

        var option = new Option()
        {
            Text = model.Text
        };
        

        
        _optionManager.AddOption(option, question);
        
        return RedirectToAction("Details", "SubTheme", new {id = question.Subtheme.Id});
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
            Option = model.Option
        };
        var addedQuestion = _questionManager.AddQuestion(question, subTheme);
        
        return RedirectToAction("Details", "SubTheme", new {id = addedQuestion.Subtheme.Id});
    
    }
    
    /*public IActionResult NextQuestion(int id)
    {
        var question = _questionManager.GetQuestion(id);
        if (question.NextQuestionId != 0)
        {
            return RedirectToAction("Question", _questionManager.GetQuestion(question.NextQuestionId));
        }
        return RedirectToAction("ThankYou", new { redirectedFlow = question.Subtheme.Flow.Name });
    }

    [HttpPost]
    public IActionResult RedirectAction(string redirectedUrl)
    {
        return Redirect(HttpUtility.UrlDecode(redirectedUrl));
    }*/
}