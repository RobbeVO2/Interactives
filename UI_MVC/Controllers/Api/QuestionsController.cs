using IA.BL;
using Microsoft.AspNetCore.Mvc;


namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class QuestionsController : ControllerBase
{
    private readonly IQuestionManager _questionManager;

    public QuestionsController(IQuestionManager questionManager)
    {
        _questionManager = questionManager;
    }
    
    [HttpDelete("{questionId}")]
    public IActionResult DeleteQuestion(int questionId)
    {
        var question = _questionManager.GetQuestion(questionId);
        if (question == null) return NotFound();
        
        _questionManager.DeleteQuestion(questionId);
        return Ok();
    }
    
}