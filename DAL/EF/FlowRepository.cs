using IA.Domain;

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
        throw new NotImplementedException();
    }

    public Flow ReadFlow(int id)
    {
        throw new NotImplementedException();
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
}