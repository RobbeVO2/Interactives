using IA.BL;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.Api;


[ApiController]
[Route("api/[controller]")]
public class FlowsController : ControllerBase
{
    private readonly IFlowManager _mgr;
    
    public FlowsController(IFlowManager manager)
    {
        _mgr = manager;
    }
    
    [HttpDelete("{flowId}")]
    public IActionResult DeleteFlow(int flowId)
    {
        var flow = _mgr.GetFlow(flowId);
        if (flow == null) return NotFound();
        
        _mgr.RemoveFlow(flowId);
        return Ok();
    }
    
    
    
    
}