using IA.DAL;
using IA.Domain;

namespace IA.BL;

public class ProjectManager : IManager<Project>
{
    private readonly IRepository<Project> _projectRepository;

    public ProjectManager(IRepository<Project> projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public IEnumerable<Project> GetAll()
    {
        return _projectRepository.GetAll();
    }

    public Project GetById(int id)
    {
        return _projectRepository.GetById(id);
    }

    public Project Create(Project project)
    {
       return _projectRepository.Add(project);
    }

    public void Update(Project project)
    {
        _projectRepository.Update(project);
    }

    public void Delete(int id)
    {
        _projectRepository.Delete(id);
    }

    public void ActivateProject(int id)
    {
        var project = _projectRepository.GetById(id);
        if(project != null)
        {
            project.IsActive = true;
            _projectRepository.Update(project);
        }
    }

    public void DeactivateProject(int id)
    {
        var project = _projectRepository.GetById(id);
        if(project != null)
        {
            project.IsActive = false;
            _projectRepository.Update(project);
        }
    }
}
