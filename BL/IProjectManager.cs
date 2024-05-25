using IA.Domain;

namespace IA.BL;

public interface IProjectManager
{
    Project GetProject(int id);
    
    IEnumerable<Project> GetAllProjects();
    
    Project GetProjectWithFlows(int id);
    
    Project AddProject(string name, DateOnly startDate, string ownerCompany);
    
    Project AddProject(string name, DateOnly startDate, string description, string ownerCompany);
    
    Project AddProject(string name, DateOnly startDate, DateOnly endDate, string ownerCompany);
    
    Project AddProject(string name, DateOnly startDate, DateOnly endDate, string description, string ownerCompany);

    IEnumerable<Project> GetProjectsOfCompany(string company);
    
    void UpdateProject(Project project);
    void UpdateProject(int projectId, string name, string description, DateOnly? endDate);
    void UpdateProjectStatus(int projectId);
    
    void RemoveProject(int id);
    
    void ActivateProject(int id);
    
    void DeactivateProject(int id);
    void LinkImageToProject(string fileName, int projectId);
}