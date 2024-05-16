using IA.BL;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.Forum;

[Route("/Forum/ForumHome")]
public class ForumHomeController : Controller
{
    private readonly IFlowManager _flowManager;

    public ForumHomeController(IFlowManager flowManager)
    {
        _flowManager = flowManager;
    }

    [HttpGet]
    public IActionResult Home()
    {
        return View("~/Views/Forum/ForumHome/Home.cshtml", _flowManager.GetAllFlowsWithProject());
    }
}