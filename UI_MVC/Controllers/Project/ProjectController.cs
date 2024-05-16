using System.ComponentModel.DataAnnotations;
using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers.Project;

public class ProjectController : Controller
{
    private readonly IProjectManager _projectManager;
    private readonly IFlowManager _flowManager;
    private readonly IEmployeeManager _employeeManager;
    private readonly UnitOfWork _uow;

    public ProjectController(IProjectManager projectManager, IFlowManager flowManager, UnitOfWork uow, IEmployeeManager employeeManager)
    {
        _projectManager = projectManager;
        _flowManager = flowManager;
        _uow = uow;
        _employeeManager = employeeManager;
    }

    // GET
    [HttpGet]
    public IActionResult Index()
    {
        var currentUserCompany = _employeeManager.GetEmployeeByName(User.Identity?.Name)?.Company;
        IEnumerable<IA.Domain.Project> platformProjects;
        if (User.IsInRole(Constants.AlgBeheerderRole))
        {
            platformProjects = _projectManager.GetAllProjects();
        }
        else
        {
            platformProjects = _projectManager.GetProjectsOfCompany(currentUserCompany);
        }
        ViewBag.Company = currentUserCompany;
        return View(platformProjects);

    }

    [HttpGet]
    public IActionResult ProjectDetails(int id)
    {
        var projects = _projectManager.GetProjectWithFlows(id);
        if (projects == null)
        {
            return NotFound();
        }

        return View(projects);
    }

    [HttpGet]
    public IActionResult AddProject(string ownerCompany)
    {
        ViewBag.OwnerCompany = ownerCompany;
        return View();
    }

    [HttpPost]
    public IActionResult AddProject(ProjectViewModel projectViewModel, string ownerCompany)
    {
        if (!ModelState.IsValid || !Validator.TryValidateObject(projectViewModel,
                new ValidationContext(projectViewModel), new List<ValidationResult>()))
        {
            return View();
        }

        _uow.StartTransaction();
        var createdProject = _projectManager.AddProject(projectViewModel.Name, projectViewModel.StartDate,
            projectViewModel.Description, ownerCompany);
        _uow.Commit();

        return RedirectToAction(nameof(Index), "Project");
    }

    [HttpGet]
    public IActionResult AddFlow(int projectId)
    {
        ViewBag.ProjectId = projectId;
        return View();
    }

    [HttpPost]
    public IActionResult AddFlow(FlowViewModel flowViewModel, int projectId)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ProjectId = projectId;
            return View();
        }

        var project = _projectManager.GetProject(projectId);

        _uow.StartTransaction();
        var addedFlow = _flowManager.AddFlow(flowViewModel.Name, flowViewModel.FlowType, project);
        _uow.Commit();

        return RedirectToAction(nameof(ProjectDetails), "Project", new { id = addedFlow.Project.Id });
    }
    
    [HttpGet]
    public IActionResult UpdateProject(int projectId)
    {
        _uow.StartTransaction();
        var project = _projectManager.GetProject(projectId);
        _uow.Commit();
        if (project == null)
        {
            return NotFound();
        }
        
        return View(project);
    }
}