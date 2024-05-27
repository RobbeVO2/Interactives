using IA.BL;
using IA.DAL;
using IA.Domain.Question;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Options;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

[Route("/Option")]
public class OptionController : Controller
{
    private readonly ISubThemeManager _subThemeManager;
    private readonly IQuestionManager _questionManager;
    private readonly IOptionManager _optionManager;
    private readonly UnitOfWork _unitOfWork;

    public OptionController(IQuestionManager questionManager, IOptionManager optionManager, UnitOfWork unitOfWork, ISubThemeManager subThemeManager)
    {
        _questionManager = questionManager;
        _optionManager = optionManager;
        _unitOfWork = unitOfWork;
        _subThemeManager = subThemeManager;
    }

    [HttpGet("{questionId:int}")]
    public IActionResult OptionsOfQuestion(int questionId)
    {
        var question = _questionManager.GetQuestion(questionId);
        return View(question);
    }
    
    [HttpGet("AddOption/{questionId:int}")]
    public IActionResult AddOptionsToQuestion(int questionId)
    {
        ViewBag.QuestionId = questionId;
        return View();
    }
    
    [HttpPost("AddOption/{questionId:int}")]
    public IActionResult AddOptionsToQuestion(AddOptionsViewModel model, int questionId)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.QuestionId = questionId;
            return View();
        }

        var question = _questionManager.GetQuestion(questionId);

        _unitOfWork.StartTransaction();
        _optionManager.AddOption(model.Text, question);
        _unitOfWork.Commit();
        return RedirectToAction("OptionsOfQuestion", new { questionId = questionId });
    }
    
    [HttpGet("EditOption/{id:int}")]
    public IActionResult EditOption(int id)
    {
        var option = _optionManager.GetOptionWithQuestion(id);
        return View(option);
    }
    
    [HttpPost("EditOption/{id:int}")]
    public IActionResult EditOption(int id, [FromBody]string newText)
    {
        _unitOfWork.StartTransaction();
        _optionManager.UpdateOption(id, newText);
        _unitOfWork.Commit();

        if (_optionManager.GetOption(id).Text == newText)
        {
            return Ok();
        }

        return BadRequest();
    }
    
    [HttpGet("linkQuestion/{optionId:int}")]
    public IActionResult LinkQuestion(int subthemeId, int optionId)
    {
        var subtheme = _subThemeManager.GetSubThemeWithQuestions(subthemeId);
        ViewBag.OptionId = optionId;
        return View(subtheme);
    }
    
    [HttpPost("MakeConditional/{questionId:int}")]
    public IActionResult MakeConditional(int questionId, int optionId)
    {
        _unitOfWork.StartTransaction();
        _optionManager.LinkQuestionToOption(questionId, optionId);
        _unitOfWork.Commit();
        
        return RedirectToAction("OptionsOfQuestion", new {questionId = _optionManager.GetOptionWithQuestion(optionId).Question.Id});
    }
}