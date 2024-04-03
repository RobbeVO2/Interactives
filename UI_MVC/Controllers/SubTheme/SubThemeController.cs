using IA.BL;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers.SubThemeViews;

public class SubThemeController : Controller
{
    private readonly ISubThemeManager _mgr;
    private readonly IFlowManager _fmgr;
    public SubThemeController(ISubThemeManager manager, IFlowManager flowManager)
    {
        _mgr = manager;
        _fmgr = flowManager;
    }
 
    // GET
    public IActionResult ChooseSubTheme(int flowId)
    {
        var flow = _fmgr.GetFlowWithSubThemesAndQuestions(flowId);
        return View(flow);
    }

    
    public IActionResult Details(int id)
    {
        Subtheme subtheme = _mgr.GetSubThemeWithQuestions(id);
        return View(subtheme);
    }
}