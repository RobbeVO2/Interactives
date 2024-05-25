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

        public DataController(IaDbContext context, IQuestionManager questionManager, IAnswerManager answerManager, IFlowManager flowManager, ISubThemeManager subThemeManager, ILogger<DataController> logger)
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
            
                var questions = _questionManager.GetQuestionsForData();

                var enumerable = questions as Question[] ?? questions.ToArray();
                if (!enumerable.Any())
                {
                    return NotFound("No questions found.");
                }

                var questionDtos = enumerable.Select(q => new QuestionDto
                {
                    Id = q.Id,
                    Content = q.Content,
                    Type = q.Type,
                    Answers = q.Answers.Select(a => new AnswerDto
                    {
                        Id = a.Id,
                        Content = a.Content
                    }).ToList()
                });

                return Ok(questionDtos);
            
            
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