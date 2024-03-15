using IA.DAL;
using IA.Domain;

namespace IA.BL.Implementation;

public class ProjectManager : IProjectManager
{
    private readonly IRepository<Project> _projectRepository;

    public ProjectManager(IRepository<Project> projectRepository)
    {
        _projectRepository = projectRepository;
    }
    
    public void ActivateProject(int id)
    {
        var project = _projectRepository.ReadById(id);
        if(project != null)
        {
            project.IsActive = true;
            _projectRepository.Update(project);
        }
    }

    public void DeactivateProject(int id)
    {
        var project = _projectRepository.ReadById(id);
        if(project != null)
        {
            project.IsActive = false;
            _projectRepository.Update(project);
        }
    }

    public Project GetProject(int id)
    {
        return _projectRepository.ReadById(id);
    }

    public IQueryable<Project> GetAllProjects()
    {
        return _projectRepository.ReadAll();
    }

    public void AddProject(Project project)
    {
        _projectRepository.Create(project);
    }

    public void UpdateProject(Project project)
    {
        _projectRepository.Update(project);
    }

    public void DeleteProject(int id)
    {
        _projectRepository.Delete(id);
    }
}
