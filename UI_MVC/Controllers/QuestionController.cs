using IA.BL;
using IA.Domain;
using IA.Domain.Question;
using Microsoft.AspNetCore.Identity;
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

        public IActionResult Question(int id, string user)
        {
            Question question = _questionManager.GetQuestionWithSubThemeAndFlow(id);
            if (question == null)
            {
                return NotFound();
            }
            ViewBag.User = user;
            return View(question);
        }

        public IActionResult ThankYou(string redirectedFlow, string user)
        {
            ViewBag.User = user;
            ViewBag.redirectedFlow = redirectedFlow;
            return View();
        }
        
        public IActionResult SubmitAnswer(int id, string answers, string user)
        {
            var question = _questionManager.GetQuestion(id);
            if (question == null)
            {
                return NotFound();
            }

            if (question.NextQuestionId != 0)
            {
                return RedirectToAction("Question", new { id = _questionManager.GetQuestion(question.NextQuestionId), user = user});
            }
           
            
            Console.WriteLine($"Question ID: {id}, Answers: {answers}");

            return RedirectToAction("ThankYou", new { redirectedFlow = question.SubTheme.Flow.Name, user = user});
        }
    }
}