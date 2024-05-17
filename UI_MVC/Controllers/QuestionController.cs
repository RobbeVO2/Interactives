using System.Web;
using IA.BL;
using IA.DAL;
using IA.Domain;
using IA.Domain.Question;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using UI_MVC.Models;
using Type = IA.Domain.Question.Type;

namespace UI_MVC.Controllers;

[Route("/{controller}")]
public class QuestionController : Controller
{
    private readonly IQuestionManager _questionManager;
    private readonly ISubThemeManager _subThemeManager;
    private readonly IOptionManager _optionManager;
    private readonly IFlowManager _flowManager;
    private readonly IParticipantManager _participantManager;
    private readonly UnitOfWork _unitOfWork;
    
    public QuestionController(IQuestionManager questionManager, ISubThemeManager subThemeManager,
        IOptionManager optionManager, UnitOfWork unitOfWork, IFlowManager flowManager, IParticipantManager participantManager)
    {
        _unitOfWork = unitOfWork;
        _flowManager = flowManager;
        _participantManager = participantManager;
        _questionManager = questionManager;
        _subThemeManager = subThemeManager;
        _optionManager = optionManager;
    }

    [HttpGet("{id:int}")]
    public IActionResult Question(int id, string user)
    {
        Question question = _questionManager.GetQuestionWithSubThemeAndFlowAndSession(id);
        if (question == null)
        {
            return NotFound();
        }
        ViewBag.User = user;
        return View(question);
    }
    
    [HttpGet("ThankYou")]
    public IActionResult ThankYou(string user, int redirectedFlow)
    {
        if (user == null)
        {
            user = _participantManager.AddDummyUser().Id.ToString();
        }
        ViewBag.User = user;
        return View(_flowManager.GetFlow(redirectedFlow));
    }


    [HttpGet("AddOptionsToQuestion/{questionId:int}")]
    public IActionResult AddOptionsToQuestion(int questionId)
    {
        ViewBag.QuestionId = questionId;
        return View();
    }


    [HttpPost("AddOptionsToQuestion/{questionId:int}")]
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


        _unitOfWork.StartTransaction();
        _optionManager.AddOption(option, question);
        _unitOfWork.Commit();
        return RedirectToAction("Details", "SubTheme", new { id = question.Subtheme.Id });
    }


    [HttpGet("AddQuestion")]
    public IActionResult AddQuestion(int subThemeId)
    {
        ViewBag.SubThemeId = subThemeId;
        return View();
    }


    [HttpPost("AddQuestion")]
    public IActionResult AddQuestion(AddQuestionViewModel model, int subThemeId)
    {
        if (!ModelState.IsValid)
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
        _unitOfWork.StartTransaction();
        var addedQuestion = _questionManager.AddQuestion(question, subTheme);
        _unitOfWork.Commit();

        return RedirectToAction("Details", "SubTheme", new { id = addedQuestion.Subtheme.Id });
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