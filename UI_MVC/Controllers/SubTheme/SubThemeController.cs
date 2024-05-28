using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers.SubTheme;

public class SubThemeController : Controller
{
    private readonly IFlowManager _fmgr;
    private readonly ISubThemeManager _mgr;
    private readonly ISessionManager _sessionManager;
    private readonly UnitOfWork _uow;

    public SubThemeController(ISubThemeManager manager, IFlowManager flowManager, UnitOfWork uow, ISessionManager sessionManager)
    {
        _mgr = manager;
        _fmgr = flowManager;
        _uow = uow;
        _sessionManager = sessionManager;
    }

    [HttpGet]
    public IActionResult ChooseFlowAndStartSessionAndDisplaySubThemes(int flowId)
    {
        var flow = _fmgr.GetFlowWithSubThemesAndQuestions(flowId);
        _uow.StartTransaction();
        _sessionManager.AddSession(flowId);
        _uow.Commit();
        return View(flow);
    }

    [HttpGet]
    public IActionResult SubThemesOfFlow(int flowId)
    {
        var flow = _fmgr.GetFlowWithSubThemesAndQuestions(flowId);
        return View(flow);
    }


    [HttpGet]
    public IActionResult EditSubTheme(int id)
    {
        var subtheme = _mgr.GetSubThemeWithFlow(id);
        return View(subtheme);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var subtheme = _mgr.GetSubThemeWithFlowAndQuestions(id);
        return View(subtheme);
    }

    [HttpGet]
    public IActionResult AddSubTheme(int flowId)
    {
        ViewBag.FlowId = flowId;
        return View();
    }

    [HttpPost]
    public IActionResult AddSubTheme(SubThemeViewModel subThemeViewModel, int flowId)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.FlowId = flowId;
            return View();
        }

        var flow = _fmgr.GetFlow(flowId);

        _uow.StartTransaction();
        var createdSubtheme = _mgr.AddSubTheme(subThemeViewModel.Description, subThemeViewModel.Title, flow);
        _uow.Commit();

        return RedirectToAction(nameof(SubThemesOfFlow), "SubTheme", new { flowId = createdSubtheme.Flow.Id });
    }
}