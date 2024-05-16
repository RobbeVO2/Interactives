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
    private readonly IPostManager _postManager;
    private readonly UnitOfWork _uow;

    public SuggestionsController(IPostManager postManager, UnitOfWork uow)
    {
        _postManager = postManager;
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
        _postManager.AddPost(text, DateTime.Now);
        _uow.Commit();
        return Ok();
    }
}