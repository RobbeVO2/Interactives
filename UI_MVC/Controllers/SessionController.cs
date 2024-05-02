using IA.BL;
using IA.DAL;
using Microsoft.AspNetCore.Mvc;

namespace UI_MVC.Controllers;


public class SessionController : Controller
{
    
    private readonly ISessionManager _sessionManager;
    private readonly UnitOfWork _uow;
    
    public SessionController(ISessionManager sessionManager, UnitOfWork uow)
    {
        _sessionManager = sessionManager;
        _uow = uow;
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
        return View(session);
    }
    
    
    
}
