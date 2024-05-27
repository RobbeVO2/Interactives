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

    public void UpdateProject(int projectId, Project entity)
    {
        var existingProject = _context.Projects.Find(projectId);

        if (existingProject != null)
        {
            existingProject.Name = entity.Name;
            existingProject.Description = entity.Description;
            existingProject.EndDate = entity.EndDate;
        }
    }
    
    public  IEnumerable<Project> ReadAllProjects()
    {
        return _context.Projects.Include(p => p.OwnerCompany);
    }

    public Project ReadProjectWithFlows(int id)
    {
        var project = _context.Projects
            .Include(p => p.Flows)
            .SingleOrDefault(p => p.Id == id);
        return project;
    }

    public Project ReadProject(int id)
    {
        return _context.Projects.Find(id);
    }

    public Project CreateProject(Project entity, string companyName)
    {
        entity.OwnerCompany = _context.Companies.SingleOrDefault(c => c.Name == companyName);
        var dbProject = _context.Projects.Add(entity);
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
        var project = ReadProject(id);
        _context.Projects.Remove(project);
    }

    public  IEnumerable<Project> ReadProjectsOfCompany(string company)
    {
        return _context.Projects.Where(p => p.OwnerCompany.Name == company);
    }

    public void LinkImageToProject(string fileName, int projectId)
    {
        var project = _context.Projects.Find(projectId);
        if (project != null) project.ImageName = fileName;
    }
}