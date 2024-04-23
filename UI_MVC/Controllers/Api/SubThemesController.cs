using IA.BL;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.Api;


[ApiController]
[Route("api/[controller]")]
public class SubThemesController : ControllerBase
{
    private readonly ISubThemeManager _subThemeManager;
    
    public SubThemesController(ISubThemeManager subThemeManager)
    {
        _subThemeManager = subThemeManager;
    }
    
    
    [HttpDelete("{subThemeId}")]
    public IActionResult DeleteSubTheme(int subThemeId)
    {
        var subTheme = _subThemeManager.GetSubTheme(subThemeId);
        if (subTheme == null) return NotFound();
        
        _subThemeManager.RemoveSubTheme(subThemeId);
        return Ok();
    }

}