using IA.BL;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models;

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
    
    [HttpGet]
    public IActionResult AddSubTheme()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult AddSubTheme(SubThemeViewModel subThemeViewModel, int flowId)
    {
        
        //2 uur
        
        if (!ModelState.IsValid)
        {
            return View();
        }
    
        var flow = _fmgr.GetFlow(flowId);

        var createdSubtheme = _mgr.AddSubTheme(subThemeViewModel.Description, subThemeViewModel.Title, flow);

        return RedirectToAction(nameof(ChooseSubTheme), "SubTheme", new { flowId = createdSubtheme.Flow.Id });
    }

    
    
}