using IA.BL;
using IA.DAL;
using IA.Domain.Question;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

// ReSharper disable once RouteTemplates.ControllerRouteParameterIsNotPassedToMethods
[Route("/{controller}")]
public class QuestionController : Controller
{
    private readonly IFlowManager _flowManager;
    private readonly IParticipantManager _participantManager;
    private readonly IQuestionManager _questionManager;
    private readonly ISubThemeManager _subThemeManager;
    private readonly IEmployeeManager _employeeManager;
    private readonly UnitOfWork _unitOfWork;

    public QuestionController(IQuestionManager questionManager, ISubThemeManager subThemeManager,
        UnitOfWork unitOfWork, IFlowManager flowManager,
        IParticipantManager participantManager, IEmployeeManager employeeManager)
    {
        _unitOfWork = unitOfWork;
        _flowManager = flowManager;
        _participantManager = participantManager;
        _employeeManager = employeeManager;
        _questionManager = questionManager;
        _subThemeManager = subThemeManager;
    }

    [HttpGet("{id:int}")]
    // ReSharper disable RouteTemplates.MethodMissingRouteParameters
    public IActionResult Question(int id)
        
    {
        var question = _questionManager.GetQuestionWithSubThemeAndFlowAndSession(id);
        if (question == null) return NotFound();
        return View(question);
    }

    [HttpGet("ThankYou")]
    public IActionResult ThankYou(int redirectedFlow)
    {
        _unitOfWork.StartTransaction();
        var user = _participantManager.AddDummyUser().Id.ToString();
        _unitOfWork.Commit();
        ViewBag.User = user;
        return View(_flowManager.GetFlow(redirectedFlow));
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
        // ReSharper restore RouteTemplates.MethodMissingRouteParameters
    }
}