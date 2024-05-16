using IA.Domain;

namespace IA.DAL;

public interface ISessionRepository
{
    Session ReadSession(int sessionId);
    
    Session ReadSessionWithFlowAndProject(int sessionId);
    
    IEnumerable<Session> ReadAllSessions();
    
    void CreateSession(int flowId);
    
    void DeleteSession(int sessionId);

    IEnumerable<Session> ReadAllSessionsWithFlowsAndProjects();
    
    int? ReadFlowIdBySessionId(int sessionId);
    void UpdateSessionEndDate(int sessionId);
}
