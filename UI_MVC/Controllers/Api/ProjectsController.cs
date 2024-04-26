using IA.BL;
using IA.DAL;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models.Dto;

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("/api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectManager _projectManager;
    private readonly UnitOfWork _uow;

    public ProjectsController(IProjectManager projectManager, UnitOfWork uow)
    {
        _projectManager = projectManager;
        _uow = uow;
    }

    [HttpPut("ToggleStatus/{projectId}")]
    public IActionResult ToggleStatus(int projectId)
    {
        try
        {
            _uow.StartTransaction();
            _projectManager.UpdateProjectStatus(projectId);
            _uow.Commit();
        }
        catch (Exception e)
        {
            return StatusCode(500, $"An error occured while updating project status: {e.Message}");
        }

        return Ok();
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