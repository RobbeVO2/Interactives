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
        
        [HttpGet("dashboard")]
        public IActionResult GetDashboardData()
        {
            var answeredQuestions = _context.Answers.Count();
            var flows = _context.Flows.Count(); // Assuming you have a Flows entity
            var subthemes = _context.Subthemes.Count(); // Assuming you have a Subthemes entity

            return Ok(new
            {
                answeredQuestions,
                flows,
                subthemes
                
            });
        }
        
        [HttpGet("flows")]
        public IActionResult GetFlowUsage()
        {
            var flowUsage = _context.Answers
                .Include(a => a.Question)
                .ThenInclude(q => q.Subtheme)
                .ThenInclude(s => s.Flow)
                .GroupBy(a => new { a.Question.Subtheme.Flow.Name, a.Question.Subtheme.Title })
                .Select(g => new { Flow = g.Key.Name, Subtheme = g.Key.Title, Usage = g.Count() })
                .ToList();

            if (!flowUsage.Any())
            {
                return NotFound("No data found for flow usage.");
            }

            return Ok(flowUsage);
        }
        
        [HttpGet("subthemes")]
        public IActionResult GetSubthemeUsage()
        {
            var subthemeUsage = _context.Answers
                .Include(a => a.Question)
                .ThenInclude(q => q.Subtheme)
                .GroupBy(a => a.Question.Subtheme.Title)
                .Select(g => new { Subtheme = g.Key, Usage = g.Count() })
                .ToList();

            if (!subthemeUsage.Any())
            {
                return NotFound("No data found for subtheme usage.");
            }

            return Ok(subthemeUsage);
        }
    }
}
