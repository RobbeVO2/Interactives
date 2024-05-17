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
    private readonly UnitOfWork _unitOfWork;
    
    public ProjectsController(IProjectManager projectManager, UnitOfWork unitOfWork)
    {
        _projectManager = projectManager;
        _unitOfWork = unitOfWork;
    }
    [HttpPut("ToggleStatus/{projectId}")]
    public IActionResult ToggleStatus(int projectId)
    {
        try
        {
            _unitOfWork.StartTransaction();
            _projectManager.UpdateProjectStatus(projectId);
            _unitOfWork.Commit();
        }
        catch (Exception e)
        {
            return StatusCode(500, $"An error occured while updating project status: {e.Message}");
        }

        return NoContent();
    }
    
    
    [HttpDelete("{projectId}")]
    public IActionResult DeleteProject(int projectId)
    {
        var project = _projectManager.GetProject(projectId);
        if (project != null)
        {
            _unitOfWork.StartTransaction();
            _projectManager.RemoveProject(projectId);
            _unitOfWork.Commit();
        }
        else
        {
            return NotFound();
        }
        
        return NoContent();
    }
    
    [HttpPut("{projectId}")]
    public IActionResult UpdateProject(int projectId, UpdateProjectDto updateProjectDto)
    {
        if (updateProjectDto == null)
        {
            return BadRequest("Invalid payload.");
        }
        
        try
        {
            _unitOfWork.StartTransaction();
            _projectManager.UpdateProject(projectId, updateProjectDto.Name, updateProjectDto.Description, updateProjectDto.EndDate);
            _unitOfWork.Commit();
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                "An error occurred while updating the project.");
        }
    }
}