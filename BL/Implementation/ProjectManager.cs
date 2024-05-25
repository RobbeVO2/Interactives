using IA.DAL;
using IA.Domain;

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

    public void LinkImageToProject(string fileName, int projectId)
    {
        _projectRepository.LinkImageToProject(fileName, projectId);
    }

    public Project GetProject(int id)
    {
        return _projectRepository.ReadProject(id);
    }

    public  IEnumerable<Project> GetAllProjects()
    {
        return _projectRepository.ReadAllProjects();
    }

    public Project GetProjectWithFlows(int id)
    {
        return _projectRepository.ReadProjectWithFlows(id);
    }

    public Project AddProject(string name, DateOnly startDate, string ownerCompany)
    {
        return AddProject(name: name, startDate: startDate, ownerCompany: ownerCompany, endDate: default, 
            description: default);
    }
    
    public Project AddProject(string name, DateOnly startDate, DateOnly endDate, string ownerCompany)
    {
        return AddProject(name: name, ownerCompany: ownerCompany, endDate: endDate, startDate: startDate, 
            description: default);

    }
    
    public Project AddProject(string name, DateOnly startDate, string description, string ownerCompany)
    {
        return AddProject(name: name, ownerCompany: ownerCompany, endDate: default, description: description,
            startDate: startDate);

    }
    
    public Project AddProject(string name, DateOnly startDate, DateOnly endDate, string description, string ownerCompany)
    {
        var project = new Project { Name = name, StartDate = startDate, EndDate = endDate, Description = description, 
            IsActive = false};
        return _projectRepository.CreateProject(project, ownerCompany);
    }

    public  IEnumerable<Project> GetProjectsOfCompany(string company)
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
    public void UpdateProject(int projectId, string name, string description, DateOnly? endDate)
    {
        var project = new Project { Name = name, Description = description, EndDate = endDate};
        _projectRepository.UpdateProject(projectId, project);
    }
    
    public void RemoveProject(int id)
    {
        _projectRepository.DeleteProject(id);
    }
}
