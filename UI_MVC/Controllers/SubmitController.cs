using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers;

public class SubmitController : Controller
{
    [HttpPost]
    public IActionResult SubmitMultipleChoice(MultipleChoiceViewModel viewModel)
    {
        List<Int32> selectedAnswers = viewModel.Answers;

        return null;

    }
}