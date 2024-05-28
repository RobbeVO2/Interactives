using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models.Dto;

namespace UI_MVC.Controllers.Api;

[ApiController]
[Route("api/[controller]/{flowId:int}")]
public class FlowsController : ControllerBase
{
    private readonly IFlowManager _mgr;
    private readonly UnitOfWork _unitOfWork;

    public FlowsController(IFlowManager manager, UnitOfWork unitOfWork)
    {
        _mgr = manager;
        _unitOfWork = unitOfWork;
    }

    [HttpDelete("")]
    public IActionResult DeleteFlow(int flowId)
    {
        var flow = _mgr.GetFlow(flowId);
        if (flow == null) return NotFound();
        _unitOfWork.StartTransaction();
        _mgr.RemoveFlow(flowId);
        _unitOfWork.Commit();
        return NoContent();
    }

    [HttpPut("")]
    public IActionResult UpdateFlow(int flowId, UpdateFlowDto updateFlowDto)
    {
        if (updateFlowDto == null) return BadRequest("Invalid payload.");

        try
        {
            _unitOfWork.StartTransaction();
            _mgr.UpdateFlow(flowId, updateFlowDto.Name, updateFlowDto.FlowType);
            _unitOfWork.Commit();
            return NoContent();
        }
        catch (Exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                "An error occurred while updating the flow.");
        }
    }
}