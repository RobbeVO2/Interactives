using System.ComponentModel.DataAnnotations;
using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UI_MVC.Models;

namespace UI_MVC.Controllers.UserInfo;

public class UserInfoController : Controller
{
    private readonly IEmailSender _emailSender;
    private readonly IUserInfoManager _userInfoManager;
    private readonly IFlowManager _flowManager;
    private readonly IParticipantManager _participantManager;
    private readonly IEmployeeManager _employeeManager;
    private readonly UnitOfWork _uow;

    public UserInfoController(IUserInfoManager userInfoManager, IFlowManager flowManager, IParticipantManager participantManager, UnitOfWork uow, IEmployeeManager employeeManager, IEmailSender emailSender)
    {
        _userInfoManager = userInfoManager;
        _flowManager = flowManager;
        _participantManager = participantManager;
        _uow = uow;
        _employeeManager = employeeManager;
        _emailSender = emailSender;
    }

    [HttpGet]
    public IActionResult AddUserInfo(int redirectedFlow, string user)
    {
        IEnumerable<IA.Domain.Flow> flows;
        if (User.Identity?.IsAuthenticated ?? false)
        {
            flows = _flowManager.GetFlowsOfCompany(_employeeManager.GetEmployeeByName(User.Identity?.Name)?.Company.Name);
        }
        else
        {
            flows = _flowManager.GetAllFlows();
        }
        if (User.IsInRole("algemeenBeheerder"))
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
        if (flowId != null)
        {
            var flowName = _flowManager.GetFlow((int)flowId)?.Name ?? "**REDACTED**";
            var companyName = _employeeManager.GetEmployeeByName(User.Identity?.Name)?.Company.Name ?? "interactives";
            _emailSender.SendEmailAsync(userInfo.Email,
                "Extra info flow " + flowName + " interactives",
                $"Hey there {userInfo.Name},\n\nThanks a bunch for signing up and leaving your contact" +
                $" details on www.interactives.site! We really appreciate it.\n\nBy opting in to receive updates on" +
                $" {flowName}, you're helping us keep the conversation going. Got any questions or suggestions?" +
                $" Feel free to shoot us a message anytime or interact with others on our discussion platform. We're" +
                $" all ears!\n\nThanks again for staying in the loop. Exciting stuff ahead!\n\nCheers,\n{companyName}"
            );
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
