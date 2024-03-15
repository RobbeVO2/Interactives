using IA.Domain;

namespace IA.BL;

public interface IProjectManager
{
    Project GetProject(int id);
    
    IQueryable<Project> GetAllProjects();
    
    void AddProject(Project project);
    
    void UpdateProject(Project project);
    
    void DeleteProject(int id);
    
    void ActivateProject(int id);
    
    void DeactivateProject(int id);
}