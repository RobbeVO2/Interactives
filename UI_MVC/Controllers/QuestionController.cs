using IA.BL;
using IA.Domain;
using IA.Domain.Question;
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

        public IActionResult Question(int id)
        {
            var question = _questionManager.GetQuestion(id);
            if (question == null)
            {
                return NotFound();
            }

            // Check if the question is of type RangeQuestion
            return View(question);
        }

        public IActionResult ThankYou()
        {
            return View();
        }
        public IActionResult SubmitAnswer(int id, List<int> answers)
        {
            var question = _questionManager.GetQuestion(id);
            if (question == null)
            {
                return NotFound();
            }

            // Save the user's answers...
            // This is just a placeholder. Replace this with your actual implementation.
            Console.WriteLine($"Question ID: {id}, Answers: {string.Join(", ", answers)}");

            return RedirectToAction("ThankYou");
        }
    }
}