using System.ComponentModel.DataAnnotations;
using IA.BL;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UI_MVC.Models;

namespace UI_MVC.Controllers.UserInfo;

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
    public IActionResult AddUserInfo(string redirectedFlow, string user)
    {
        var flows = _flowManager.GetAllFlows();
        if (flows == null || !flows.Any())
        {
            return NoContent();
        }

        ViewBag.User = user;
        ViewBag.Flows = flows.Select(f => new SelectListItem { Value = f.Id.ToString(), Text = f.Name }).ToList();
        ViewBag.redirectedFlow = redirectedFlow;
        return View();
    }
    
    [HttpPost]
    public IActionResult AddUserInfo(IA.Domain.UserInfo userInfo, string user)
    {
        try
        {
            userInfo = _userInfoManager.AddUserInfo(userInfo.Name, userInfo.Email, userInfo.PhoneNumber, user);
        }
        catch (ValidationException e)
        {
            Console.WriteLine(e);
            return View(userInfo);
        }
        return RedirectToAction("ThankYou","Question", new {redirectedFlow = _flowManager.GetFlow(userInfo.Participant.FlowId).Name, user = user});

    }
}

