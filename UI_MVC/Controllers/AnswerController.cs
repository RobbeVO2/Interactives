using System.ComponentModel.DataAnnotations;
using System.Formats.Asn1;
using IA.BL;
using IA.DAL;
using IA.Domain.Question;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using UI_MVC.Models;
using Type = IA.Domain.Question.Type;


namespace UI_MVC.Controllers;
[Route("/Answer")]
public class AnswerController : Controller
{
    private readonly IAnswerManager _answerManager;
    private readonly IQuestionManager _questionManager;
    private readonly IParticipantManager _participantManager;
    private readonly ISubThemeManager _subThemeManager;
    private readonly IOptionManager _optionManager;
    private readonly UnitOfWork _unitOfWork;

    
    public AnswerController(IAnswerManager answerManager, IQuestionManager questionManager, ISubThemeManager subThemeManager, UnitOfWork unitOfWork, IParticipantManager participantManager, IOptionManager optionManager)
    {
        _answerManager = answerManager;
        _questionManager = questionManager;
        _subThemeManager = subThemeManager;
        _unitOfWork = unitOfWork;
        _participantManager = participantManager;
        _optionManager = optionManager;
    }
    

    [HttpGet("answerForm/{id}")]
    [HttpGet("answerForm/{id:int}")]
    public IActionResult AnswerForm(int id)
    {
        var question = _questionManager.GetQuestion(id);
        return View(question);
    }

    private Question GetNextQuestionByQuestionOrderPlacement(Question question)
    {
        Question nextQuestion = null;
        var questionsInSubtheme = _subThemeManager.GetQuestionsBySubtheme(question.Subtheme.Id)
            .OrderBy(q => q.QuestionOrderPlacement)
            .ToList();
        
        int currentIndex = questionsInSubtheme.FindIndex(q => q.Id == question.Id);

        if (currentIndex != -1)
        {
            int nextIndex = currentIndex + 1;
            if (nextIndex < questionsInSubtheme.Count)
            {
                nextQuestion = questionsInSubtheme[nextIndex];
            }
            else if (question.Subtheme.Flow.FlowType == FlowType.Circular) 
            {
                nextQuestion = questionsInSubtheme.First(); 
            }
        }

        return nextQuestion;
    }

    private int GetMostChosenOption(List<int> chosenOptions)
    {
        if (chosenOptions == null || !chosenOptions.Any())
        {
            throw new ArgumentException("The list of chosen options cannot be null or empty.");
        }

        var frequencyMap = new Dictionary<int, int>();
        int mostFrequentOption = chosenOptions.First();
        int maxCount = 0;

        foreach (var option in chosenOptions)
        {
            if (!frequencyMap.ContainsKey(option))
            {
                frequencyMap[option] = 1;
            }
            else
            {
                frequencyMap[option]++;
            }

            if (frequencyMap[option] > maxCount)
            {
                mostFrequentOption = option;
                maxCount = frequencyMap[option];
            }
        }

        return mostFrequentOption;
    }

    private Question GetNextQuestionByOption(int optionId, Question question)
    {
        Question nextQuestion;
        var selectedOption = _optionManager.GetOption(optionId);
        if(selectedOption != null && selectedOption.NextQuestionId != null)
        {
            var nextQuestionId = (int)selectedOption.NextQuestionId;
            nextQuestion = _questionManager.GetQuestion(nextQuestionId);
        }
        else
        {
            nextQuestion = GetNextQuestionByQuestionOrderPlacement(question);
        }

        return nextQuestion;
    }
    
    [HttpPost]
    public IActionResult AddAnswerToQuestion(int questionId, string answerText, string user, bool cameFromQr, int optionId)
    {
        _unitOfWork.StartTransaction();
        _answerManager.AddAnswerToQuestion(questionId, answerText, _participantManager.GetUserById(user));
        _unitOfWork.Commit();
        
        var question = _questionManager.GetQuestion(questionId);
        if (question == null)
        {
            return NotFound();
        }
        
        Question nextQuestion;
        if (question.QuestionOrderPlacement == default && question.QuestionIdBeforeConditional != default)
        {
            var unconditionalQuestion = _questionManager.GetQuestion(question.QuestionIdBeforeConditional);
            nextQuestion = GetNextQuestionByQuestionOrderPlacement(unconditionalQuestion);
            
        } else if (optionId > 0)
        {
            nextQuestion = GetNextQuestionByOption(optionId, question);
        } else if (question.Type == Type.Range)
        {
            if (!answerText.IsNullOrEmpty())
            {
                var selectedOptions = answerText.Split(",");
                List<int> chosenOptions = new List<int>();
                foreach (var option in selectedOptions)
                {
                    if (Int32.TryParse(option, out var optId))
                    {
                        chosenOptions.Add(optId);
                    }
                }
                var mostChosenOption = GetMostChosenOption(chosenOptions);
                nextQuestion = GetNextQuestionByOption(mostChosenOption, question);
            }
            else
            {
                nextQuestion = GetNextQuestionByQuestionOrderPlacement(question);
            }
            
        }
        else
        {
            nextQuestion = GetNextQuestionByQuestionOrderPlacement(question);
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
        
        var questionsInSubtheme = _subThemeManager.GetQuestionsBySubtheme(question.Subtheme.Id)
            .OrderBy(q => q.QuestionOrderPlacement)
            .ToList();

        int currentIndex = questionsInSubtheme.FindIndex(q => q.Id == questionId);
    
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
                nextQuestion = questionsInSubtheme.First(); 
            }
        }

        return nextQuestion != null ? RedirectToAction("Question", "Question", new { id = nextQuestion.Id }) : RedirectToAction("ThankYou", "Question");
    }
}