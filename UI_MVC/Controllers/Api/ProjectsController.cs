using IA.BL;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models.Dto;

namespace UI_MVC.Controllers.Api;


[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectManager _projectManager;
    
    public ProjectsController(IProjectManager projectManager)
    {
        _projectManager = projectManager;
    }
    
    
    // [HttpPost]
    // public ActionResult AddProject(AddProjectDto project)
    // {
    //     var createdProject = _projectManager.AddProject(project.Name, project.StartDate, project.Description);
    //     if (createdProject == null) return BadRequest("Project not created");
    //     
    //     return CreatedAtAction("GetProject",
    //         new {projectId = createdProject.Id},
    //         createdProject); 
    // }


}