using IA.BL;
using IA.DAL;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models.Dto;

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class SubThemesController : ControllerBase
{
    private readonly ISubThemeManager _subThemeManager;
    private readonly UnitOfWork _unitOfWork;

    public SubThemesController(ISubThemeManager subThemeManager, UnitOfWork unitOfWork)
    {
        _subThemeManager = subThemeManager;
        _unitOfWork = unitOfWork;
    }
    
    
    [HttpDelete("{subThemeId}")]
    public IActionResult DeleteSubTheme(int subThemeId)
    {
        var subTheme = _subThemeManager.GetSubTheme(subThemeId);
        if (subTheme == null) return NotFound();
        
        _subThemeManager.RemoveSubTheme(subThemeId);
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
            _subThemeManager.ChangeQuestionOrder(updateOrderDto.QuestionIds);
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

        var updatedSubTheme = new IA.Domain.SubTheme(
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