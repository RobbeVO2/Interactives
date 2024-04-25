using IA.DAL;
using IA.Domain;
using Microsoft.AspNetCore.Identity;

namespace IA.BL.Implementation;

public class ProjectManager : IProjectManager
{
    private readonly IProjectRepository _projectRepository;

    public ProjectManager(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }
    
    public void ActivateProject(int id)
    {
        var project = _projectRepository.ReadProject(id);
        if (project == null) return;
        project.IsActive = true;
        _projectRepository.UpdateProject(project);
    }

    public void DeactivateProject(int id)
    {
        var project = _projectRepository.ReadProject(id);
        if (project == null) return;
        project.IsActive = false;
        _projectRepository.UpdateProject(project);
    }

    public Project GetProject(int id)
    {
        return _projectRepository.ReadProject(id);
    }

    public IQueryable<Project> GetAllProjects()
    {
        return _projectRepository.ReadAllProjects();
    }

    public Project GetProjectWithFlows(int id)
    {
        return _projectRepository.ReadProjectWithFlows(id);
    }

    public Project AddProject(string name, DateOnly startDate, string maintainerName = null)
    {
        return AddProject(name: name, startDate: startDate, maintainerName: maintainerName, endDate: default, description: default);
    }
    
    public Project AddProject(string name, DateOnly startDate, DateOnly endDate, string maintainerName = null)
    {
        return AddProject(name: name, maintainerName: maintainerName, endDate: endDate, startDate: startDate,
            description: default);
    }
    
    public Project AddProject(string name, DateOnly startDate, string description, string maintainerName = null)
    {
        return AddProject(name: name, maintainerName: maintainerName, endDate: default, description: description,
            startDate: startDate);
    }
    
    public Project AddProject(string name, DateOnly startDate, DateOnly endDate, string description, string maintainerName = null)
    {
        var project = new Project { Name = name, StartDate = startDate, EndDate = endDate, Description = description, 
            IsActive = false, Maintainers = new List<IdentityUser>()};
        if (maintainerName != null)
        {
            project = GrantAccessToProject(maintainerName, project);
        }
        return _projectRepository.CreateProject(project);
    }

    public Project GrantAccessToProject(string maintainerName, Project project)
    {
        return _projectRepository.GrantAccessToProject(maintainerName, project);
    }

    public void UpdateProject(Project project)
    {
        _projectRepository.UpdateProject(project);
    }

    public void DeleteProject(int id)
    {
        _projectRepository.DeleteProject(id);
    }
}
