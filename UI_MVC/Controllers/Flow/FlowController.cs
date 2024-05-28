using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.Flow;

public class FlowController : Controller
{
    private readonly IFlowManager _mgr;

    public FlowController(IFlowManager manager)
    {
        _mgr = manager;
    }


    [HttpGet]
    public IActionResult UpdateFlow(int flowId)
    {
        var flow = _mgr.GetFlowWithProject(flowId);
        return View(flow);
    }
}