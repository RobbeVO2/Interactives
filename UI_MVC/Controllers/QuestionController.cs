using IA.BL;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers
{
    public class QuestionController : Controller
    {
        private readonly IQuestionManager _questionManager;

        public QuestionController(IQuestionManager questionManager)
        {
            _questionManager = questionManager;
        }

        public async Task<IActionResult> Flow()
        {
            var questions = _questionManager.GetAllQuestions();

            var currentQuestion = questions.FirstOrDefault();

            var questionViewModel = new QuestionViewModel
            {
                // Map properties from currentQuestion to questionViewModel
            };

            return View(questionViewModel);
        }

        [HttpPost]
        public IActionResult Flow(int questionId, int answerId)
        {
            if (ModelState.IsValid)
            {
                _questionManager.ProcessAnswer(questionId, answerId);

                return RedirectToAction("NextQuestion");
            }

            return View();
        }

        public IActionResult NextQuestion()
        {
            var nextQuestion = _questionManager.GetNextQuestion();

            if (nextQuestion == null)
            {
                return RedirectToAction("ThankYou");
            }

            var questionViewModel = new QuestionViewModel
            {
                // Map properties from nextQuestion to questionViewModel
            };

            return View("Flow", questionViewModel);
        }

        public IActionResult ThankYou()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SubmitAnswer(OpenQuestionViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Verwerk het ingediende antwoord hier, bijvoorbeeld door het op te slaan in de database
                return RedirectToAction("ThankYou");
            }

            return RedirectToAction("ThankYou");
        }
    }
}