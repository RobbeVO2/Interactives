using IA.Domain;
using Microsoft.EntityFrameworkCore;

namespace IA.DAL.EF;

public class SessionRepository : ISessionRepository
{
    private readonly IaDbContext _context;
    
    public SessionRepository(IaDbContext context)
    {
        _context = context;
    }
    
    public Session ReadSession(int sessionId)
    {
        return _context.Sessions.Find(sessionId);
    }
    
    public Session ReadSessionWithFlowAndProject(int sessionId)
    {
        return _context.Sessions.Include(s => s.Flow)
            .ThenInclude(f => f.Project)
            .SingleOrDefault(s => s.Id == sessionId);
    }

    public IEnumerable<Session> ReadAllSessions()
    {
        return _context.Sessions;
    }

    public void CreateSession(int flowId)
    {
        var flow = _context.Flows.Find(flowId);
        var session = new Session
        {
            Flow = flow,
            StartTime = DateTime.Now
        };
        _context.Sessions.Add(session);
    }

    public void DeleteSession(int sessionId)
    {
        _context.Sessions.Remove(ReadSession(sessionId));
    }

    public  IEnumerable<Session> ReadAllSessionsWithFlowsAndProjects()
    {
        return _context.Sessions.Include(s => s.Flow).ThenInclude(f => f.Project);
    }

    public int? ReadFlowIdBySessionId(int sessionId)
    {
        var session = _context.Sessions.Include(s => s.Flow).SingleOrDefault(s => s.Id == sessionId);
        return session?.Flow.Id;
    }

    public void UpdateSessionEndDate(int sessionId)
    {
        var session = ReadSession(sessionId);
        session.EndTime = DateTime.Now;
    }
}
