using System.ComponentModel.DataAnnotations;
using IA.BL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers.Project;

public class ProjectController : Controller
{
    private readonly IProjectManager _projectManager;
    private readonly IFlowManager _flowManager;
    
    public ProjectController(IProjectManager projectManager, IFlowManager flowManager)
    {
        _projectManager = projectManager;
        _flowManager = flowManager;
    }
    
    // GET
    [HttpGet]
    public IActionResult Index()
    {
        var projects = _projectManager.GetAllProjects();
        var platformProjects = new List<IA.Domain.Project>();
        foreach (var project in projects)
        {
            foreach (var maintainer in project.Maintainers)
            {
                if (maintainer.UserName == User.Identity?.Name)
                {
                    platformProjects.Add(project);
                }
            }
        }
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
    
    public IActionResult AddProject()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult AddProject(ProjectViewModel projectViewModel)
    {
        if (!ModelState.IsValid || !Validator.TryValidateObject(projectViewModel, new ValidationContext(projectViewModel), new List<ValidationResult>()))
        {
            return View();
        }
        
        var createdProject = _projectManager.AddProject(projectViewModel.Name, projectViewModel.StartDate, projectViewModel.Description, User.Identity?.Name);
        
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



        var addedFlow = _flowManager.AddFlow(flowViewModel.Name, flowViewModel.FlowType, project);
        
        return RedirectToAction(nameof(ProjectDetails), "Project", new { id = addedFlow.Project.Id });
    }
}