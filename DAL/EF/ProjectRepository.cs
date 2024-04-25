using IA.Domain;
using Microsoft.EntityFrameworkCore;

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
        return _context.Projects.Include(p => p.Maintainers);
    }

    public Project ReadProjectWithFlows(int id)
    {
        var project = _context.Projects
            .Include(p => p.Flows)
            .FirstOrDefault(p => p.Id == id);
        return project;
    }

    public Project ReadProject(int id)
    {
        return _context.Projects.Find(id);
    }

    public Project CreateProject(Project entity)
    {
        var dbProject = _context.Projects.Add(entity);
        _context.SaveChanges();
        return dbProject.Entity;
    }

    public void UpdateProject(Project entity)
    {
        var existingProject = ReadProject(entity.Id);

        if (existingProject == null)
        {
            return;
        }

        var entityProperties = typeof(Project).GetProperties();

        foreach (var prop in entityProperties)
        {
            if (prop.Name == "Id") continue;
            var updatedValue = prop.GetValue(entity);

            prop.SetValue(existingProject, updatedValue);
        }

        _context.SaveChanges();
    }

    public void DeleteProject(int id)
    {
        throw new NotImplementedException();
    }

    public Project GrantAccessToProject(string maintainerName, Project project)
    {
        var maintainer = _context.Users.SingleOrDefault(u => u.UserName == maintainerName);
        project.Maintainers.Add(maintainer);
        return project;
    }
}