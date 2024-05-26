using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IA.DAL.EF;
using System.Linq;
using System.Text;
using IA.BL;
using IA.Domain.Question;
using UI_MVC.Models.Dto;
using Type = IA.Domain.Question.Type;

namespace UI_MVC.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : ControllerBase
    {
        private readonly IaDbContext _context;
        private readonly IQuestionManager _questionManager;
        private readonly IAnswerManager _answerManager;
        private readonly IFlowManager _flowManager;
        private readonly ISubThemeManager _subThemeManager;
        private readonly ILogger<DataController> _logger;

        public DataController(IaDbContext context, IQuestionManager questionManager, IAnswerManager answerManager,
            IFlowManager flowManager, ISubThemeManager subThemeManager, ILogger<DataController> logger)
        {
            _context = context;
            _questionManager = questionManager;
            _answerManager = answerManager;
            _flowManager = flowManager;
            _subThemeManager = subThemeManager;
            _logger = logger;
        }


        [HttpGet("questions")]
        public IActionResult GetQuestions()
        {
            var questions = _context.Questions
                .Include(q => q.Option)
                .Include(q => q.Subtheme)
                .Where(q => (q.Type == Type.Range || q.Type == Type.MultipleChoice || q.Type == Type.SingleChoice) &&
                            q.Answers.Any())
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
            var summary = _answerManager.GetAnswersSummary(questionId);

            if (!summary.Any())
            {
                return NotFound("No data found for this question ID.");
            }

            return Ok(summary);
        }

        [HttpGet("dashboard")]
        public IActionResult GetDashboardData()
        {
            var answeredQuestions = _answerManager.GetAnswers().Count();
            var flows = _flowManager.GetAllFlows().Count();
            var subthemes = _subThemeManager.GetAllSubThemes().Count();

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
            var flowUsage = _answerManager.GetFlowUsage();

            if (!flowUsage.Any())
            {
                return NotFound("No data found for flow usage.");
            }

            return Ok(flowUsage);
        }

        [HttpGet("subthemes")]
        public IActionResult GetSubthemeUsage()
        {
            var subthemeUsage = _answerManager.GetSubthemeUsage();

            if (!subthemeUsage.Any())
            {
                return NotFound("No data found for subtheme usage.");
            }

            return Ok(subthemeUsage);
        }

        [HttpGet("export")]
        public IActionResult ExportData()
        {
            var answers = _answerManager.GetAnswersForExport();
            if (!answers.Any())
            {
                return NotFound("No data found for export.");
            }

            return Ok(answers);
        }
    }
}