using IA.Domain;

namespace IA.BL;

public interface IProjectManager
{
    Project GetProject(int id);
    
    IQueryable<Project> GetAllProjects();
    
    Project GetProjectWithFlows(int id);
    
    Project AddProject(string name, DateOnly startDate, string maintainerName);
    
    Project AddProject(string name, DateOnly startDate, string description, string maintainerName);
    
    Project AddProject(string name, DateOnly startDate, DateOnly endDate, string maintainerName);
    
    Project AddProject(string name, DateOnly startDate, DateOnly endDate, string description, string maintainerName);

    Project GrantAccessToProject(string maintainerName, Project project);
    
    void UpdateProject(Project project);
    
    void DeleteProject(int id);
    
    void ActivateProject(int id);
    
    void DeactivateProject(int id);
}