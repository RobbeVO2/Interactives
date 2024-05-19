using IA.BL;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers;

public class DataController : Controller
{
    private readonly IAnswerManager _answerManager;

    public DataController(IAnswerManager answerManager)
    {
        _answerManager = answerManager;
    }

    public IActionResult DataAnalysis()
    {
        var data = _answerManager.GetAnswersWithQuestionAndSubtheme().ToList();
        return View(data);
    }

}
