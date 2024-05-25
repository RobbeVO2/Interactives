using IA.BL;
using IA.DAL;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers
{
    [Route("Forum")]
    public class ForumController : Controller
    {
        private readonly IForumManager _forumManager;
        private readonly IParticipantManager _participantManager;
        private readonly UnitOfWork _uow;

        public ForumController(IForumManager forumManager, IParticipantManager participantManager, UnitOfWork uow)
        {
            _forumManager = forumManager;
            _participantManager = participantManager;
            _uow = uow;
        }

        [HttpGet("Index")]
        public IActionResult Index()
        {
            var forumQuestions = _forumManager.GetAllForumQuestionsWithAnswer();
            return View(forumQuestions);
        }
        
        [HttpPost("AnswerQuestion")]
        public IActionResult AnswerQuestion(string author, string content, int forumQuestionId)
        {
            _uow.StartTransaction();
            _forumManager.AddAnswerToQuestion(author, content, forumQuestionId);
            _uow.Commit();
            
            return RedirectToAction("Index", "Forum");
        }

        [HttpPost("AnswerAnswer")]
        public IActionResult AnswerAnswer(string author, string content, int forumAnswerId)
        {
            _uow.StartTransaction();
            _forumManager.AddAnswerToAnswer(author, content, forumAnswerId);
            _uow.Commit();
            
            return RedirectToAction("Index", "Forum");
        }
        
        [HttpPost("PostQuestion")]
        public IActionResult PostQuestion(string author, string questionTitle, string questionContent)
        {
            
            _uow.StartTransaction();
            _forumManager.AddForumQuestion(author, questionTitle, questionContent);
            _uow.Commit();
            
            return RedirectToAction("Index", "Forum");
        }
    }
}