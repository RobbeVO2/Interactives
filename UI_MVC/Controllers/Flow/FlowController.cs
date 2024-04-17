using IA.BL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using UI_MVC.Models;

namespace UI_MVC.Controllers.Flow;

public class FlowController : Controller
{
    // GET
    private readonly IFlowManager _mgr;
    private readonly IProjectManager _pmgr;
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