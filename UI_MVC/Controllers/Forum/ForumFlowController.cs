using IA.BL;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.Forum;

public class ForumFlowController : Controller
{
    private readonly IPostManager _postManager;

    public ForumFlowController(IPostManager postManager)
    {
        _postManager = postManager;
    }

    [HttpGet]
    public IActionResult Index(int flowId)
    {
        var posts = _postManager.GetPostsByFlow(flowId);
        return View("~/Views/Forum/ForumFlow/Index.cshtml", posts);
    }
}