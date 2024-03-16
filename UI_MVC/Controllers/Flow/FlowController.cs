using IA.BL;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.Flow;

public class FlowController : Controller
{
    // GET
    private readonly IFlowManager _mgr;
    public FlowController(IFlowManager manager)
    {
        _mgr = manager;
    }

    public IActionResult Index()
    {
        var flows = _mgr.GetAllFlows();
        return View(flows);
    }
}