using System.Security.Claims;
using IA.BL;
using IA.DAL.EF;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UI_MVC.Models.Dto;
using Type = IA.Domain.Question.Type;

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class DataController : ControllerBase
{
    private readonly IAnswerManager _answerManager;
    private readonly IaDbContext _context;
    private readonly IFlowManager _flowManager;
    private readonly ISubThemeManager _subThemeManager;
    private readonly IProjectManager _projectManager;
    private readonly IEmployeeManager _employeeManager;


    public DataController(IaDbContext context, IAnswerManager answerManager,
        IFlowManager flowManager, ISubThemeManager subThemeManager, IProjectManager projectManager,
        IEmployeeManager employeeManager)
    {
        _context = context;
        _answerManager = answerManager;
        _flowManager = flowManager;
        _subThemeManager = subThemeManager;
        _projectManager = projectManager;
        _employeeManager = employeeManager;
    }


    [HttpGet("questions")]
    public IActionResult GetQuestions()
    {
        // Haal de projecten van de huidige gebruiker op
        var userName = User.Identity?.Name;
        var employee = _employeeManager.GetEmployeeByName(userName);
        var companyName = employee.Company.Name;
        var projectsCurrentUser = _projectManager.GetProjectsOfCompany(companyName).ToList();

        // Haal de flows op voor de projecten van de huidige gebruiker
        var flows = projectsCurrentUser.SelectMany(p => _flowManager.GetFlowsByProjectId(p.Id)).ToList();

        // Haal de subthema's op voor de flows
        var subthemes = flows.SelectMany(f => _subThemeManager.GetSubThemesByFlowId(f.Id)).ToList();

        // Haal de vragen op voor de subthema's
        var questions = _context.Questions
            .Include(q => q.Option)
            .Include(q => q.Subtheme)
            .Where(q => (q.Type == Type.Range || q.Type == Type.MultipleChoice || q.Type == Type.SingleChoice) &&
                        q.Answers.Any() && subthemes.Contains(q.Subtheme))
            .Select(q => new
            {
                q.Id,
                q.Content,
                q.Type,
                Options = q.Option.Select(o => new { o.Id, o.Text }).ToList(),
                Subtheme = q.Subtheme != null ? new
                {
                    SubthemeId = q.Subtheme.Id, 
                    q.Subtheme.Title,
                    ProjectId = q.Subtheme.Flow.Project.Id  // assuming there is a ProjectId field in the Subtheme entity
                } : null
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


    [HttpGet("User")]
    public IActionResult GetUser()
    {
        if (User.Identity?.Name == null || !User.Identity.IsAuthenticated)
        {
            return NotFound("No user found.");
        }

        var userName = User.Identity.Name;
        var employee = _employeeManager.GetEmployeeByName(userName);

        if (employee == null || employee.Company == null)
        {
            return NotFound("No company found for the current user.");
        }

        var companyName = employee.Company.Name;
        var projects = _projectManager.GetProjectsOfCompany(companyName).ToList();
        var projectsDto = new List<CompanyProjectsDto>();
        foreach (var pr in projects)
        {
            var prodto = new CompanyProjectsDto
            {
                Id = pr.Id,
                Name = pr.Name,
                IsActive = pr.IsActive,
                StartDate = pr.StartDate,
                EndDate = pr.EndDate,
                Description = pr.Description,
                ImageName = pr.ImageName,
            };
            projectsDto.Add(prodto);
        }

        if (!projectsDto.Any())
        {
            return NotFound("No projects found for the current user's company.");
        }

        return Ok(projectsDto);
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
    
    [HttpGet("flowsBySubtheme/{subthemeId:int}")]
    public IActionResult GetFlowsBySubthemeId(int subthemeId)
    {
        var flows = _flowManager.GetFlowsBySubthemeId(subthemeId);
        if (!flows.Any()) return NotFound("No flows found for this subtheme ID.");

        var flowsDto = flows.Select(flow => new
        {
            flow.Id,
            flow.Name
        });

        return Ok(flowsDto);
    }


    [HttpGet("flows")]
    public IActionResult GetFlowUsage()
    {
        var flowUsage = _answerManager.GetFlowUsage();

        if (!flowUsage.Any()) return NotFound("No data found for flow usage.");

        return Ok(flowUsage);
    }

    [HttpGet("subthemes")]
    public IActionResult GetSubthemeUsage()
    {
        var subthemeUsage = _answerManager.GetSubthemeUsage();

        if (!subthemeUsage.Any()) return NotFound("No data found for subtheme usage.");

        return Ok(subthemeUsage);
    }
    
    [HttpGet("projects")]
    public IActionResult GetProjectsByFlowId(int flowId)
    {
        var projects = _projectManager.GetProjectsByFlowId(flowId);
        if (!projects.Any()) return NotFound("No projects found for this flow ID.");

        var projectsDto = projects.Select(pr => new
        {
            pr.Id,
            pr.Name,
            pr.IsActive,
            pr.StartDate,
            pr.EndDate,
            pr.Description,
            pr.ImageName
        });

        return Ok(projectsDto);
    }


    [HttpGet("export")]
    public IActionResult ExportData()
    {
        var answers = _answerManager.GetAnswersForExport();
        if (!answers.Any()) return NotFound("No data found for export.");

        return Ok(answers);
    }
}