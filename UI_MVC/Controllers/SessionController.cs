using IA.BL;
using IA.DAL;
using IA.Domain;
using Microsoft.AspNetCore.Mvc;
using UI_MVC.Models.Dto;

namespace UI_MVC.Controllers;

public class SessionController : Controller
{
    private readonly IEmployeeManager _employeeManager;

    private readonly ISessionManager _sessionManager;

    public SessionController(ISessionManager sessionManager, IEmployeeManager employeeManager)
    {
        _sessionManager = sessionManager;
        _employeeManager = employeeManager;
    }

    [HttpGet]
    public IActionResult AllSessions()
    {
        var sessions = _sessionManager.GetAllSessionsWithFlowsAndProjects();
        return View(sessions);
    }

    [HttpGet]
    public IActionResult ChooseSession(int sessionId)
    {
        var session = _sessionManager.GetSessionWithFlowAndProject(sessionId);
        ViewBag.Begeleider = _employeeManager.GetEmployeeByName(User.Identity?.Name)?.Id;
        return View(new Tuple<Session, AddNoteDto>(session, new AddNoteDto()));
    }
}