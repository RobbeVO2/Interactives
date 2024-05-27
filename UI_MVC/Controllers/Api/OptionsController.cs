using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("/api/{controller}")]
public class OptionsController : Controller
{
    private readonly IOptionManager _optionManager;
    private readonly UnitOfWork _uow;

    public OptionsController(IOptionManager optionManager, UnitOfWork uow)
    {
        _optionManager = optionManager;
        _uow = uow;
    }
    
    [HttpDelete("{optionId:int}")]
    public IActionResult DeleteOption(int optionId)
    {
        _uow.StartTransaction();
        _optionManager.DeleteOption(optionId);
        _uow.Commit();

        if (_optionManager.GetOption(optionId) == null)
        {
            return Ok();
        }

        return BadRequest();
    }
}