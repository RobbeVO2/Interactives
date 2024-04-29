using IA.Domain;

namespace IA.BL;

public interface IProjectManager
{
    Project GetProject(int id);
    
    IQueryable<Project> GetAllProjects();
    
    Project GetProjectWithFlows(int id);
    
    Project AddProject(string name, DateOnly startDate);
    
    Project AddProject(string name, DateOnly startDate, string description);
    
    Project AddProject(string name, DateOnly startDate, DateOnly endDate);
    
    Project AddProject(string name, DateOnly startDate, DateOnly endDate, string description);
    
    void UpdateProject(Project project);
    void UpdateProjectStatus(int projectId);
    
    void DeleteProject(int id);
    
    void ActivateProject(int id);
    
    void DeactivateProject(int id);
}