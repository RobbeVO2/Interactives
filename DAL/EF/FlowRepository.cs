using IA.Domain;

namespace IA.DAL.EF;

public class FlowRepository : IRepository<Flow>
{
    private readonly IaDbContext _context;
    
    public FlowRepository(IaDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Flow> ReadAll()
    {
        throw new NotImplementedException();
    }

    public Flow ReadById(int id)
    {
        throw new NotImplementedException();
    }

    public Flow Create(Flow entity)
    {
        throw new NotImplementedException();
    }

    public void Update(Flow entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }
}