using Microsoft.AspNetCore.Mvc;
using System.Linq;
using IA.BL;
using Microsoft.EntityFrameworkCore;
using IA.DAL.EF;
using Type = IA.Domain.Question.Type; 

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class DataController : ControllerBase
{
    private readonly IaDbContext _context;
    private readonly IQuestionManager _questionManager;
    private readonly IAnswerManager _answerManager;

    public DataController(IQuestionManager questionManager, IAnswerManager answerManager)
    {
        _questionManager = questionManager;
        _answerManager = answerManager;
    }
    
    [HttpGet("questions")]
    public IActionResult GetQuestions()
    {
        var questions = _questionManager.GetDataQuestions();

        if (!questions.Any()) {
            return NotFound("No questions found.");
        }

        return Ok(questions);
    }
    [HttpGet("{questionId}")]
    public IActionResult GetAnswersSummary(int questionId)
    {
        var summary = _answerManager.GetAnswersSummary(questionId);

        if (!summary.Any()) {
            return NotFound("No data found for this question ID.");
        }

        return Ok(summary);
    }

}