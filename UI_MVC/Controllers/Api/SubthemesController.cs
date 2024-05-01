using IA.BL;
using IA.DAL;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models.Dto;

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class SubthemesController : ControllerBase
{
    private readonly ISubThemeManager _subThemeManager;
    private readonly UnitOfWork _unitOfWork;

    public SubthemesController(ISubThemeManager subThemeManager, UnitOfWork unitOfWork)
    {
        _subThemeManager = subThemeManager;
        _unitOfWork = unitOfWork;
    }
    
    
    [HttpDelete("{subthemeId}")]
    public IActionResult DeleteSubTheme(int subthemeId)
    {
        var subTheme = _subThemeManager.GetSubTheme(subthemeId);
        if (subTheme == null) return NotFound();
        
        _unitOfWork.StartTransaction();
        _subThemeManager.RemoveSubTheme(subthemeId);
        _unitOfWork.Commit();
        return Ok();
    }


    [HttpGet]
    public IActionResult UpdateQuestionOrder(UpdateQuestionOrderDto updateOrderDto)
    {
        if (updateOrderDto == null)
        {
            return BadRequest("Invalid payload.");
        }

        try
        {
            _unitOfWork.StartTransaction();
            _subThemeManager.ChangeQuestionOrder(updateOrderDto.QuestionIds);
            _unitOfWork.Commit();
            return Ok();
        }
        catch (Exception ex)
        {
            // Log the exception and return an error response
            return StatusCode(StatusCodes.Status500InternalServerError,
                "An error occurred while updating the question order.");
        }
    }

    [HttpPut("{subthemeId}")]
    public IActionResult UpdateSubTheme(int subThemeId, UpdateSubThemeDto updateSubThemeDto)
    {
        if (updateSubThemeDto == null)
        {
            return BadRequest("Invalid payload.");
        }

        var updatedSubTheme = new Subtheme(
            updateSubThemeDto.Title,
            updateSubThemeDto.Description);

        try
        {
            _unitOfWork.StartTransaction();
            _subThemeManager.UpdateSubTheme(subThemeId, updatedSubTheme);
            _unitOfWork.Commit();
            return Ok();
        }
        catch (Exception ex)
        {
            // Log the exception and return an error response
            return StatusCode(StatusCodes.Status500InternalServerError,
                "An error occurred while updating the subtheme.");
        }
    }
}