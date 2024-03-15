using IA.BL;
using IA.Domain;
using IA.Domain.Question;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class RangeQuestionController : Controller
{
    private readonly IQuestionManager _rangeQuestionManager;

    public RangeQuestionController(IQuestionManager rangeQuestionManager)
    {
        _rangeQuestionManager = rangeQuestionManager;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new RangeQuestion());
    }

    [HttpPost]
    public IActionResult Create(RangeQuestion rangeQuestion)
    {
        _rangeQuestionManager.SaveRangeQuestion(rangeQuestion);
        TempData["SuccessMessage"] = "Range question created successfully.";
        return RedirectToAction("Create");
    }

    [HttpGet]
    public IActionResult Answer(int id)
    {
        var rangeQuestion = _rangeQuestionManager.GetQuestion(id);
        var viewModel = new RangeQuestionViewModel
        {
            RangeQuestionId = rangeQuestion.Id,
            QuestionText = rangeQuestion.Content,
            SelectedValue = 0
        };
        return View(viewModel);
    }

    public IActionResult SubmitAnswer()
    {
        throw new NotImplementedException();
    }
}