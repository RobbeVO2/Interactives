using IA.BL;
using IA.DAL;
using IA.Domain.Question;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.Api
{
    [Route("/api/[controller]")]
    [ApiController]
    public class AnswersController : ControllerBase
    {
        private readonly IQuestionManager _questionManager;
        private readonly ISubThemeManager _subThemeManager;
        private readonly UnitOfWork _uow;

        public AnswersController(IQuestionManager questionManager, ISubThemeManager subThemeManager, UnitOfWork uow)
        {
            _questionManager = questionManager;
            _subThemeManager = subThemeManager;
            _uow = uow;
        }

        [HttpPost("NextQuestion/{questionId}")]
        public IActionResult NextQuestion(int questionId)
        {
            try
            {
                var question = _questionManager.GetQuestion(questionId);

                var questionsInSubtheme = _subThemeManager.GetQuestionsBySubtheme(question.Subtheme.Id)
                    .OrderBy(q => q.QuestionOrderPlacement)
                    .ToList();

                var currentIndex = questionsInSubtheme.FindIndex(q => q.Id == questionId);

                // Determine the next question based on the current index
                Question nextQuestion = null;
                if (currentIndex != -1)
                {
                    int nextIndex = currentIndex + 1;
                    if (nextIndex < questionsInSubtheme.Count)
                    {
                        nextQuestion = questionsInSubtheme[nextIndex];
                    }
                    else if (question.Subtheme.Flow.FlowType == FlowType.Circular)
                    {
                        nextQuestion = questionsInSubtheme.First(); // Loop back to the first question
                    }
                }

                if (nextQuestion != null)
                {
                    // Construct the URL of the next question's view
                    string nextQuestionUrl = Url.Action("Question", "Question", new { id = nextQuestion.Id });
                    return Ok(nextQuestionUrl);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

            // Return a default response if there is no next question
            return NotFound();
        }
    }
}