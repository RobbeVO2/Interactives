using IA.Domain;

namespace IA.DAL.EF;

public class ProjectRepository : IProjectRepository
{
    
    private readonly IaDbContext _context;
    
    public ProjectRepository(IaDbContext context)
    {
        _context = context;
    }
    
    public IQueryable<Project> ReadAllProjects()
    {
        throw new NotImplementedException();
    }

    public Project ReadProject(int id)
    {
        throw new NotImplementedException();
    }

    public Project CreateProject(Project entity)
    {
        throw new NotImplementedException();
    }

    public void UpdateProject(Project entity)
    {
        throw new NotImplementedException();
    }

    public void DeleteProject(int id)
    {
        throw new NotImplementedException();
    }
}