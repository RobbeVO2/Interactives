using IA.BL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models.Dto;

namespace UI_MVC.Controllers.Api;


[ApiController]
[Route("api/[controller]")]
public class SubthemesController : ControllerBase
{
    private readonly ISubThemeManager _subThemeManager;
    
    public SubthemesController(ISubThemeManager subThemeManager)
    {
        _subThemeManager = subThemeManager;
    }
    
    
    [HttpDelete("{subthemeId}")]
    public IActionResult DeleteSubTheme(int subthemeId)
    {
        var subTheme = _subThemeManager.GetSubTheme(subthemeId);
        if (subTheme == null) return NotFound();
        
        _subThemeManager.RemoveSubTheme(subthemeId);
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
            return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the question order.");
        }
    }

}