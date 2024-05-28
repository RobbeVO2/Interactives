using IA.Domain;

namespace IA.DAL;

public interface ISessionRepository
{
    Session ReadSessionWithFlowAndProject(int sessionId);

    IEnumerable<Session> ReadAllSessions();

    void CreateSession(int flowId);

    void DeleteSession(int sessionId);

    IEnumerable<Session> ReadAllSessionsWithFlowsAndProjects();

    int? ReadFlowIdBySessionId(int sessionId);
    void UpdateSessionEndDate(int sessionId);
}