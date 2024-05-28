using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class QuestionsController : ControllerBase
{
    private readonly IQuestionManager _questionManager;
    private readonly UnitOfWork _unitOfWork;

    public QuestionsController(IQuestionManager questionManager, UnitOfWork unitOfWork)
    {
        _questionManager = questionManager;
        _unitOfWork = unitOfWork;
    }

    [HttpDelete("{questionId:int}")]
    public IActionResult DeleteQuestion(int questionId)
    {
        var question = _questionManager.GetQuestion(questionId);
        if (question == null) return NotFound();
        _unitOfWork.StartTransaction();
        _questionManager.DeleteQuestion(questionId);
        _unitOfWork.Commit();
        return NoContent();
    }

    [HttpGet("key")]
    public IActionResult GetKey()
    {
        if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
        {
            const string api = "AIzaSyDozpFz5zl_isOtrvTc03e3_F-zSIQ2eOA";
            return Ok(api);
        }
        else
        {
            var api = Environment.GetEnvironmentVariable("API_KEY_CHECKER");
            return Ok(api);
        }
    }
}