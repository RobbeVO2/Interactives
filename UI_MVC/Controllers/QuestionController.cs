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
        private readonly ISubThemeManager _subThemeManager;

        public QuestionController(IQuestionManager questionManager, ISubThemeManager subThemeManager)
        {
            _questionManager = questionManager;
            _subThemeManager = subThemeManager;
        }

        public IActionResult Question(int id)
        {
            Question question = _questionManager.GetQuestionWithSubtheme(id);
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
        public IActionResult SubmitAnswer(int id, string answers)
        {
            var question = _questionManager.GetQuestion(id);
            if (question == null)
            {
                return NotFound();
            }

            if (question.NextQuestionId != 0)
            {
                return RedirectToAction("Question", _questionManager.GetQuestion(question.NextQuestionId));
            }
           
            
            Console.WriteLine($"Question ID: {id}, Answers: {answers}");

            return RedirectToAction("ThankYou");
        }
        
    }
}