using System.ComponentModel.DataAnnotations;
using IA.BL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers.Project;

public class ProjectController : Controller
{

    private readonly IProjectManager _projectManager;
    
    public ProjectController(IProjectManager projectManager)
    {
        _projectManager = projectManager;
    }
    
    // GET
    [HttpGet]
    public IActionResult Index()
    {
        var projects = _projectManager.GetAllProjects();
        return View(projects);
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
    
    public IActionResult Add()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult Add(ProjectViewModel projectViewModel)
    {
        if (!ModelState.IsValid || !Validator.TryValidateObject(projectViewModel, new ValidationContext(projectViewModel), new List<ValidationResult>()))
        {
            return View();
        }
        
        var createdProject = _projectManager.AddProject(projectViewModel.Name, projectViewModel.StartDate, projectViewModel.Description);
        
        return RedirectToAction(nameof(ProjectDetails), "Project", new { id = createdProject.Id });
    }
}