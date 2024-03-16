using IA.Domain;
using Microsoft.EntityFrameworkCore;

namespace IA.DAL.EF;

public class FlowRepository : IFlowRepository
{
    private readonly IaDbContext _context;
    
    public FlowRepository(IaDbContext context)
    {
        _context = context;
    }

    public IQueryable<Flow> ReadAllFlows()
    {
        return _context.Flows;
    }

    public Flow ReadFlow(int id)
    {
        return _context.Flows.FirstOrDefault(f => f.Id == id);
    }

    public Flow CreateFlow(Flow entity)
    {
        throw new NotImplementedException();
    }

    public void UpdateFlow(Flow entity)
    {
        throw new NotImplementedException();
    }

    public void DeleteFlow(int id)
    {
        throw new NotImplementedException();
    }

    public Flow ReadFlowWithSubThemes(int id)
    {
        return _context.Flows.Include(f => f.Subthemes).ThenInclude(s => s.Questions).FirstOrDefault(f => f.Id == id);
    }
}