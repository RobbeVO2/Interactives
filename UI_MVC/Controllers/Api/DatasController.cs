using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using IA.DAL.EF;
using Type = IA.Domain.Question.Type; // Zorg dat dit het correcte pad naar je DbContext is

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class DataController : ControllerBase
{
    private readonly IaDbContext _context;

    public DataController(IaDbContext context)
    {
        _context = context;
    }
    [HttpGet("questions")]
    public IActionResult GetQuestions()
    {
       // var questions = _context.Questions.ToList();
      
       var questions = _context.Questions
            .Where(q => q.Type == Type.Range || q.Type == Type.MultipleChoice || q.Type == Type.SingleChoice)
            .ToList();

        if (!questions.Any()) {
            return NotFound("No questions found.");
        }

        return Ok(questions);
    }
    [HttpGet("{questionId}")]
    public IActionResult GetAnswersSummary(int questionId)
    {
        var summary = _context.Answers
            .Where(a => a.Question.Id == questionId)
            .GroupBy(a => a.Content)
            .Select(g => new { Response = g.Key, Count = g.Count() })
            .ToList();

        if (!summary.Any()) {
            return NotFound("No data found for this question ID.");
        }

        return Ok(summary);
    }

}