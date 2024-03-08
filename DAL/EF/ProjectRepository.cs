using IA.Domain;

namespace IA.DAL.EF;

public class ProjectRepository : IRepository<Project>
{
    
    private readonly IaDbContext _context;
    
    public ProjectRepository(IaDbContext context)
    {
        _context = context;
    }
    
    public IEnumerable<Project> GetAll()
    {
        throw new NotImplementedException();
    }

    public Project GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Project Add(Project entity)
    {
        throw new NotImplementedException();
    }

    public void Update(Project entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }
}