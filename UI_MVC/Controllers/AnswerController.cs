using System.ComponentModel.DataAnnotations;
using System.Formats.Asn1;
using IA.BL;
using IA.DAL;
using IA.Domain.Question;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;


namespace UI_MVC.Controllers;
[Route("/Answer")]
public class AnswerController : Controller
{
    private readonly IAnswerManager _answerManager;
    private readonly IQuestionManager _questionManager;
    private readonly IParticipantManager _participantManager;
    private readonly ISubThemeManager _subThemeManager;
    private readonly UnitOfWork _unitOfWork;

    
    public AnswerController(IAnswerManager answerManager, IQuestionManager questionManager, ISubThemeManager subThemeManager, UnitOfWork unitOfWork, IParticipantManager participantManager)
    {
        _answerManager = answerManager;
        _questionManager = questionManager;
        _subThemeManager = subThemeManager;
        _unitOfWork = unitOfWork;
        _participantManager = participantManager;
    }
   
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("answerForm/{id}")]
    [HttpGet("answerForm/{id:int}")]
    public IActionResult AnswerForm(int id, string user)
    {
        var question = _questionManager.GetQuestion(id);
        ViewBag.User = user;
        return View(question);
    }


    [HttpPost]
    public IActionResult AddAnswerToQuestion(int questionId, string answerText, string user, bool cameFromQr)
    {
        _unitOfWork.StartTransaction();
        _answerManager.AddAnswerToQuestion(questionId, answerText, _participantManager.GetUserById(user));
        _unitOfWork.Commit();
        
        var question = _questionManager.GetQuestion(questionId);
        if (question == null)
        {
            return NotFound();
        }
        

        // Get all questions for the same subtheme, ordered by QuestionOrderPlacement
        var questionsInSubtheme = _subThemeManager.GetQuestionsBySubtheme(question.Subtheme.Id)
            .OrderBy(q => q.QuestionOrderPlacement)
            .ToList();

        // Find the index of the current question
        int currentIndex = questionsInSubtheme.FindIndex(q => q.Id == questionId);
    
        // Determine the next question based on the current index
        Question nextQuestion = null;
        if (currentIndex != -1)
        {
            int nextIndex = currentIndex + 1;
            if (nextIndex < questionsInSubtheme.Count)
            {
                nextQuestion = questionsInSubtheme[nextIndex];
            }
            else if (question.Subtheme.Flow.FlowType == FlowType.Circular) // Handle circular flow of questions
            {
                nextQuestion = questionsInSubtheme.First(); // Loop back to the first question
            }
        }

        if (nextQuestion != null && !cameFromQr)
        {
            return RedirectToAction("Question", "Question", new { id = nextQuestion.Id, user = user });
        }
        
        return RedirectToAction("ThankYou", "Question" , new { user = user, redirectedFlow = question.Subtheme.Flow.Id});
    }


    [HttpGet("{questionId:int}")]
    public IActionResult NextQuestion(int questionId)
    {
        var question = _questionManager.GetQuestion(questionId);
        
        // Get all questions for the same subtheme, ordered by QuestionOrderPlacement
        var questionsInSubtheme = _subThemeManager.GetQuestionsBySubtheme(question.Subtheme.Id)
            .OrderBy(q => q.QuestionOrderPlacement)
            .ToList();

        // Find the index of the current question
        int currentIndex = questionsInSubtheme.FindIndex(q => q.Id == questionId);
    
        // Determine the next question based on the current index
        Question nextQuestion = null;
        if (currentIndex != -1)
        {
            int nextIndex = currentIndex + 1;
            if (nextIndex < questionsInSubtheme.Count)
            {
                nextQuestion = questionsInSubtheme[nextIndex];
            }
            else if (question.Subtheme.Flow.FlowType == FlowType.Circular) // Handle circular flow of questions
            {
                nextQuestion = questionsInSubtheme.First(); // Loop back to the first question
            }
        }

        return nextQuestion != null ? RedirectToAction("Question", "Question", new { id = nextQuestion.Id }) : RedirectToAction("ThankYou", "Question");
    }
}