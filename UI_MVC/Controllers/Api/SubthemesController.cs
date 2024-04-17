using IA.BL;
using Microsoft.AspNetCore.Mvc;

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

}