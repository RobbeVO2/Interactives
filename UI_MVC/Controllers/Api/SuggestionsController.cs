using IA.BL;
using IA.DAL;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("/api/{controller}")]
public class SuggestionsController : Controller
{
    private readonly ISuggestionManager _suggestionManager;
    private readonly UnitOfWork _uow;

    public SuggestionsController(ISuggestionManager suggestionManager, UnitOfWork uow)
    {
        _suggestionManager = suggestionManager;
        _uow = uow;
    }

    [HttpPost("CreateSuggestion")]
    public IActionResult CreateSuggestion([FromBody]string text)
    {
        if (text.IsNullOrEmpty())
        {
            return BadRequest("suggestion needs a text");
        }
        if (!ModelState.IsValid)
        {
            return BadRequest("suggestion wrongly created");
        }
        _uow.StartTransaction();
        _suggestionManager.AddSuggestion(text, DateTime.Now);
        _uow.Commit();
        return Ok();
    }
}