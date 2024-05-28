using IA.Domain;

namespace IA.BL;

public interface ISessionManager
{
    Session GetSessionWithFlowAndProject(int sessionId);

    IEnumerable<Session> GetAllSessionsWithFlowsAndProjects();

    void AddSession(int flowId);


    void ChangeSessionEndDate(int sessionId);
}