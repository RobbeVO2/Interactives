using IA.BL;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

namespace UI_MVC.Controllers.SubTheme;

public class SubThemeController : Controller
{
    private readonly ISubThemeManager _mgr;
    private readonly IFlowManager _fmgr;
    public SubThemeController(ISubThemeManager manager, IFlowManager flowManager)
    {
        _mgr = manager;
        _fmgr = flowManager;
    }
 
    [HttpGet]
    public IActionResult ChooseSubTheme(int flowId)
    {
        var flow = _fmgr.GetFlowWithSubThemesAndQuestions(flowId);
        return View(flow);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        Subtheme subtheme = _mgr.GetSubThemeWithQuestions(id);
        return View(subtheme);
    }
}