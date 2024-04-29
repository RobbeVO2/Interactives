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
        return AddProject(name: name, startDate: startDate, companyName: maintainerName, endDate: default, description: default);
    }
    
    public Project AddProject(string name, DateOnly startDate, DateOnly endDate, string maintainerName = null)
    {
        return AddProject(name: name, companyName: maintainerName, endDate: endDate, startDate: startDate,
            description: default);
    }
    
    public Project AddProject(string name, DateOnly startDate, string description, string maintainerName = null)
    {
        return AddProject(name: name, companyName: maintainerName, endDate: default, description: description,
            startDate: startDate);
    }
    
    public Project AddProject(string name, DateOnly startDate, DateOnly endDate, string description, string companyName = null)
    {
        var project = new Project { Name = name, StartDate = startDate, EndDate = endDate, Description = description, 
            IsActive = false, OwnerCompany = companyName};
        return _projectRepository.CreateProject(project);
    }

    public IQueryable<Project> GetProjectsOfCompany(string company)
    {
        return _projectRepository.ReadProjectsOfCompany(company);
    }

    public void UpdateProject(Project project)
    {
        _projectRepository.UpdateProject(project);
    }

    public void UpdateProjectStatus(int projectId)
    {
        var status = _projectRepository.ReadProject(projectId).IsActive;
        _projectRepository.UpdateProjectStatus(projectId, !status);
    }

    public void DeleteProject(int id)
    {
        _projectRepository.DeleteProject(id);
    }
}
