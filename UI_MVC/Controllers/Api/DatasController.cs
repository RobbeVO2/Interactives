using IA.BL;
using IA.DAL.EF;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Type = IA.Domain.Question.Type;

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class DataController : Controller
{
    private readonly IAnswerManager _answerManager;
    private readonly IaDbContext _context;
    private readonly IFlowManager _flowManager;
    private readonly IEmployeeManager _employeeManager;

    public DataController(IaDbContext context, IAnswerManager answerManager,
        IFlowManager flowManager, IEmployeeManager employeeManager)
    {
        _context = context;
        _answerManager = answerManager;
        _flowManager = flowManager;
        _employeeManager = employeeManager;
    }


    [HttpGet("questions")]
    public IActionResult GetQuestions()
    {
        if (User.IsInRole("algemeenBeheerder"))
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
            
            if (!questions.Any()) return NotFound("No questions found.");
            return Ok(questions);
        }
        else
        {
            var company = _employeeManager.GetEmployeeByName(User.Identity?.Name)?.Company;
            var questions = _context.Questions
                .Include(q => q.Option)
                .Include(q => q.Subtheme)
                .Where(q => (q.Type == Type.Range || q.Type == Type.MultipleChoice || q.Type == Type.SingleChoice) &&
                            q.Answers.Any() && q.Subtheme.Flow.Project.OwnerCompany == company)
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
            
            if (!questions.Any()) return NotFound("No questions found.");
            return Ok(questions);
        }
    }


    [HttpGet("{questionId:int}")]
    public IActionResult GetAnswersSummary(int questionId)
    {
        var summary = _answerManager.GetAnswersSummary(questionId);

        if (!summary.Any()) return NotFound("No data found for this question ID.");

        return Ok(summary);
    }

    [HttpGet("dashboard")]
    public IActionResult GetDashboardData()
    {
        int answeredQuestions;
        List<IA.Domain.Flow> flows;
        if (!User.IsInRole("algemeenBeheerder"))
        {
            var company = _employeeManager.GetEmployeeByName(User.Identity?.Name)?.Company;
            answeredQuestions = _answerManager.GetAnswersWithQuestionAndSubthemeOfCompany(company).Count();
            flows = _flowManager.GetFlowsOfCompany(company?.Name).ToList();
        }
        else
        {
            answeredQuestions = _answerManager.GetAnswersWithQuestionAndSubtheme().Count();
            flows = _flowManager.GetAllFlows().ToList();
        }
        
        var flowCount = flows.Count;
        var subthemes = new List<Subtheme>();
        flows.ForEach(f => subthemes.AddRange(f.Subthemes));
        
        return Ok(new
        {
            answeredQuestions,
            flows = flowCount,
            subthemes = subthemes.Count
        });
    }

    [HttpGet("flows")]
    public IActionResult GetFlowUsage()
    {
        IEnumerable<FlowSummary> flowUsage;
        if (!User.IsInRole("algemeenBeheerder"))
        {
            var company = _employeeManager.GetEmployeeByName(User.Identity?.Name)?.Company;
            flowUsage = _answerManager.GetFlowUsage(company);
        }
        else
        {
            flowUsage = _answerManager.GetFlowUsage();
        }
        if (!flowUsage.Any()) return NotFound("No data found for flow usage.");

        return Ok(flowUsage);
    }

    [HttpGet("subthemes")]
    public IActionResult GetSubthemeUsage()
    {
        IEnumerable<SubthemeSummary> subthemeUsage;
        if (!User.IsInRole("algemeenBeheerder"))
        {
            var company = _employeeManager.GetEmployeeByName(User.Identity?.Name)?.Company;
            subthemeUsage = _answerManager.GetSubthemeUsage(company);
        }
        else
        {
            subthemeUsage = _answerManager.GetSubthemeUsage();
        }
        if (!subthemeUsage.Any()) return NotFound("No data found for flow usage.");

        return Ok(subthemeUsage);
    }

    [HttpGet("export")]
    public IActionResult ExportData()
    {
        IEnumerable<Answer> answers;
        if (!User.IsInRole("algemeenBeheerder"))
        {
            var company = _employeeManager.GetEmployeeByName(User.Identity?.Name)?.Company;
            answers = _answerManager.GetAnswersForExport(company);
        }
        else
        {
            answers = _answerManager.GetAnswersForExport();
        }
        
        if (!answers.Any()) return NotFound("No data found for export.");

        return Ok(answers);
    }
}