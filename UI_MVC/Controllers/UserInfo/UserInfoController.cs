using System.ComponentModel.DataAnnotations;
using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UI_MVC.Models;

namespace UI_MVC.Controllers.UserInfo;

public class UserInfoController : Controller
{
    private readonly IUserInfoManager _userInfoManager;
    private readonly IFlowManager _flowManager;
    private readonly UnitOfWork _uow;

    public UserInfoController(IUserInfoManager userInfoManager, IFlowManager flowManager, UnitOfWork uow)
    {
        _userInfoManager = userInfoManager;
        _flowManager = flowManager;
        _uow = uow;
    }

    [HttpGet]
    
    public IActionResult AddUserInfo(string redirectedFlow)
    {
        var flows = _flowManager.GetAllFlows();
        if (flows == null || !flows.Any())
        {
            return NoContent();
        }
        ViewBag.Flows = flows.Select(f => new SelectListItem { Value = f.Id.ToString(), Text = f.Name }).ToList();
        ViewBag.redirectedFlow = redirectedFlow;
        return View();
    }
    [HttpPost]
    public IActionResult AddUserInfo(IA.Domain.UserInfo userInfo)
    {
        try
        {
            _uow.StartTransaction();
            _userInfoManager.AddUserInfo(userInfo.Name, userInfo.Email, userInfo.PhoneNumber, userInfo.FlowId);
            _uow.Commit();
        }
        catch (ValidationException e)
        {
            Console.WriteLine(e);
            return View(userInfo);
        }
        return RedirectToAction("ThankYou","Question", new {redirectedFlow = _flowManager.GetFlow(userInfo.FlowId).Name});

    }
}

