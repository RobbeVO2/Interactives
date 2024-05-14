using IA.DAL;
using IA.Domain;

namespace IA.BL.Implementation;

public class SessionManager : ISessionManager
{
    
    private readonly ISessionRepository _sessionRepository;
    
    public SessionManager(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }
    
    
    public Session GetSession(int sessionId)
    {
        return _sessionRepository.ReadSession(sessionId);
    }
    
    public Session GetSessionWithFlowAndProject(int sessionId)
    {
        return _sessionRepository.ReadSessionWithFlowAndProject(sessionId);
    }

    public IEnumerable<Session> GetAllSessions()
    {
        return _sessionRepository.ReadAllSessions();
    }

    public  IEnumerable<Session> GetAllSessionsWithFlowsAndProjects()
    {
        return _sessionRepository.ReadAllSessionsWithFlowsAndProjects();
    }

    public void AddSession(int flowId)
    {
        _sessionRepository.CreateSession(flowId);
    }

    public int? GetFlowIdBySessionId(int sessionId)
    {
        return _sessionRepository.ReadFlowIdBySessionId(sessionId);
    }

    public void RemoveSession(int sessionId)
    {
        _sessionRepository.DeleteSession(sessionId);
    }

    public void ChangeSessionEndDate(int sessionId)
    {
        _sessionRepository.UpdateSessionEndDate(sessionId);
    }
}
