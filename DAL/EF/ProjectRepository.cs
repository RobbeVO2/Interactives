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
        return _context.Projects;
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
        //_context.SaveChanges(); zou vervangen moeten zijn door de UnitOfWork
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

        //_context.SaveChanges(); zou vervangen moeten zijn door de UnitOfWork
    }

    public void UpdateProjectStatus(int projectId, bool status)
    {
        var project = ReadProject(projectId);

        if (project == null)
        {
            return;
        }

        project.IsActive = status;
    }

    public void DeleteProject(int id)
    {
        throw new NotImplementedException();
    }

    public IQueryable<Project> ReadProjectsOfCompany(string company)
    {
        return _context.Projects.Where(p => p.OwnerCompany == company);
    }
}