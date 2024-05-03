using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using UI_MVC.Models;

namespace UI_MVC.Controllers.Flow;

public class FlowController : Controller
{

    private readonly IFlowManager _mgr;
    private readonly IProjectManager _pmgr;
    private readonly UnitOfWork _uow;
    public FlowController(IFlowManager manager, UnitOfWork uow)
    {
        _mgr = manager;
        _uow = uow;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var flows = _mgr.GetAllFlows();
        return View(flows);
    }

    [HttpGet]
    public IActionResult UpdateFlow(int flowId)
    {
        var flow = _mgr.GetFlow(flowId);
        return View(flow);
    }
    
    
    
}