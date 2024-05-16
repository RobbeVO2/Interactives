﻿using System.ComponentModel.DataAnnotations;
using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UI_MVC.Models;

namespace UI_MVC.Controllers.UserInfo;

public class UserInfoController : Controller
{
    private readonly IUserInfoManager _userInfoManager;
    private readonly IFlowManager _flowManager;
    private readonly IParticipantManager _participantManager;
    private readonly IEmployeeManager _employeeManager;
    private readonly UnitOfWork _uow;

    public UserInfoController(IUserInfoManager userInfoManager, IFlowManager flowManager, IParticipantManager participantManager, UnitOfWork uow, IEmployeeManager employeeManager)
    {
        _userInfoManager = userInfoManager;
        _flowManager = flowManager;
        _participantManager = participantManager;
        _uow = uow;
        _employeeManager = employeeManager;
    }

    [HttpGet]
    public IActionResult AddUserInfo(int redirectedFlow, string user)
    {
        IEnumerable<IA.Domain.Flow> flows;
        if (User.Identity?.IsAuthenticated ?? false)
        {
            flows = _flowManager.GetFlowsOfCompany(_employeeManager.GetEmployeeByName(User.Identity?.Name).Company);
        }
        else
        {
            flows = _flowManager.GetAllFlows();
        }
        if (!User.IsInRole(Constants.AlgBeheerderRole))
        {
            flows = _flowManager.GetAllFlows();
        }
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
    public IActionResult AddUserInfo(IA.Domain.UserInfo userInfo, int? flowId, string user)
    {
        try
        {
            _uow.StartTransaction();
            userInfo = _userInfoManager.AddUserInfo(userInfo.Name, userInfo.Email, userInfo.PhoneNumber, user, flowId);
            _uow.Commit();
        }
        catch (ValidationException e)
        {
            Console.WriteLine(e);
            return View(userInfo);
        }
        return RedirectToAction("ThankYou","Question", new {redirectedFlow = userInfo.Participant.FlowId, user = user});
    }
    
    [HttpPost]
    public IActionResult CreateDummyParticipantFromAnywhere(bool comesFromThankYou)
    {
        var user = _participantManager.AddDummyUser();
        if (comesFromThankYou)
        {
            return RedirectToAction("AddUserInfo", new { user = user.Id });
        }
        return RedirectToAction("ThankYou", "Question", new { user = user.Id });
    }
}
