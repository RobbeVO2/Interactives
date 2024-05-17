using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IA.DAL.EF;
using System.Linq;
using Type = IA.Domain.Question.Type;

namespace UI_MVC.Controllers.Api
{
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
            var questions = _context.Questions
                .Include(q => q.Option)
                .Include(q => q.Subtheme)
                .Where(q => (q.Type == Type.Range || q.Type == Type.MultipleChoice || q.Type == Type.SingleChoice) && q.Answers.Any())
                .Select(q => new 
                {
                    q.Id,
                    q.Content,
                    q.Type,
                    Options = q.Option.Select(o => new { o.Id, o.Text }).ToList(),
                    Subtheme = q.Subtheme != null ? new { q.Subtheme.Id, q.Subtheme.Title } : null
                })
                .ToList()
                .GroupBy(q => q.Subtheme?.Title ?? "Geen subthema")
                .Select(g => new 
                {
                    Subtheme = g.Key,
                    Questions = g.ToList()
                })
                .ToList();

            if (!questions.Any())
            {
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

            if (!summary.Any())
            {
                return NotFound("No data found for this question ID.");
            }

            return Ok(summary);
        }
    }
}
