using IA.Domain;

namespace IA.BL;



public interface ISessionManager
{
    Session GetSession(int sessionId);
    
    Session GetSessionWithFlowAndProject(int sessionId);
    
    IEnumerable<Session> GetAllSessions();
    
    IQueryable<Session> GetAllSessionsWithFlowsAndProjects();
    
    void AddSession(int flowId);
    
    int? GetFlowIdBySessionId(int sessionId);
    
    
    
    void RemoveSession(int sessionId);

    void ChangeSessionEndDate(int sessionId);
}
