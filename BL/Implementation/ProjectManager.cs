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
        if(project != null)
        {
            project.IsActive = true;
            _projectRepository.UpdateProject(project);
        }
    }

    public void DeactivateProject(int id)
    {
        var project = _projectRepository.ReadProject(id);
        if(project != null)
        {
            project.IsActive = false;
            _projectRepository.UpdateProject(project);
        }
    }

    public Project GetProject(int id)
    {
        return _projectRepository.ReadProject(id);
    }

    public IQueryable<Project> GetAllProjects()
    {
        return _projectRepository.ReadAllProjects();
    }

    public void AddProject(Project project)
    {
        _projectRepository.CreateProject(project);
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
