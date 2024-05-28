using IA.BL;
using IA.Domain.Question;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.Api;

[Route("/api/[controller]")]
[ApiController]
public class AnswersController : ControllerBase
{
    private readonly IQuestionManager _questionManager;
    private readonly ISubThemeManager _subThemeManager;

    public AnswersController(IQuestionManager questionManager, ISubThemeManager subThemeManager)
    {
        _questionManager = questionManager;
        _subThemeManager = subThemeManager;
    }

    [HttpPost("NextQuestion/{questionId:int}")]
    public IActionResult NextQuestion(int questionId)
    {
        try
        {
            var question = _questionManager.GetQuestion(questionId);

            var questionsInSubtheme = _subThemeManager.GetQuestionsBySubtheme(question.Subtheme.Id)
                .OrderBy(q => q.QuestionOrderPlacement)
                .ToList();

            var currentIndex = questionsInSubtheme.FindIndex(q => q.Id == questionId);

            Question nextQuestion = null;
            if (currentIndex != -1)
            {
                var nextIndex = currentIndex + 1;
                if (nextIndex < questionsInSubtheme.Count)
                    nextQuestion = questionsInSubtheme[nextIndex];
                else if (question.Subtheme.Flow.FlowType == FlowType.Circular)
                    nextQuestion = questionsInSubtheme.First();
            }

            if (nextQuestion != null)
            {
                var nextQuestionUrl = Url.Action("Question", "Question", new { id = nextQuestion.Id });
                return Ok(nextQuestionUrl);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

        return NotFound();
    }
}