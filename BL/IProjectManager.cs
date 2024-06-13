using IA.Domain;

namespace IA.BL;

public interface IProjectManager
{
    Project GetProject(int id);

    IEnumerable<Project> GetAllProjects();

    Project GetProjectWithFlows(int id);

    // ReSharper disable once UnusedMethodReturnValue.Global
    Project AddProject(string name, DateOnly startDate, string description, string ownerCompany);
    

    IEnumerable<Project> GetProjectsOfCompany(string company);
    
    void UpdateProject(int projectId, string name, string description, DateOnly? endDate);
    void UpdateProjectStatus(int projectId);

    void RemoveProject(int id);
    
    void LinkImageToProject(string fileName, int projectId);
    IEnumerable<Project> GetProjectsByFlowId(int flowId);
}