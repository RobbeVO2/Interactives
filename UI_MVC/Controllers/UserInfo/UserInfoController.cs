using IA.BL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UI_MVC.Models;

namespace IA.UI_MVC.Controllers.UserInfo;

public class UserInfoController : Controller
{
    private readonly IUserInfoManager _userInfoManager;
    private readonly IFlowManager _flowManager;

    public UserInfoController(IUserInfoManager userInfoManager, IFlowManager flowManager)
    {
        _userInfoManager = userInfoManager;
        _flowManager = flowManager;
    }

    [HttpGet]
    
    public IActionResult AddUserInfo()
    {
        var flows = _flowManager.GetAllFlows();
        if (flows == null || !flows.Any())
        {
            // Handle the case when there are no flows
            // This could be returning an error view, or adding a default flow
            
        }
        else
        {
            ViewBag.Flows = flows.Select(f => new SelectListItem { Value = f.Id.ToString(), Text = f.Name }).ToList();
        }

        return View();
    }
    [HttpPost]
    public IActionResult PostUserInfo(UserInfoViewModel userInfo)
    {
        _userInfoManager.AddUserInfo(userInfo.Name, userInfo.Email, userInfo.PhoneNumber, userInfo.FlowId);
        
        return RedirectToAction("ThankYou","Question");
    }
}

