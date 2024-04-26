using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.Api;


[ApiController]
[Route("api/[controller]")]
public class FlowsController : ControllerBase
{
    private readonly IFlowManager _mgr;
    private readonly UnitOfWork _uow;
    
    public FlowsController(IFlowManager manager, UnitOfWork uow)
    {
        _mgr = manager;
        _uow = uow;
    }
    
    [HttpDelete("{flowId}")]
    public IActionResult DeleteFlow(int flowId)
    {
        var flow = _mgr.GetFlow(flowId);
        if (flow == null) return NotFound();
        
        _uow.StartTransaction();
        _mgr.RemoveFlow(flowId);
        _uow.Commit();
        return Ok();
    }
    
    
    
    
}