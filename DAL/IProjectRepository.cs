using IA.Domain;

namespace IA.DAL;

public interface IProjectRepository
{
    public IEnumerable<Project> ReadAllProjects();

    public Project ReadProjectWithFlows(int id);

    public Project ReadProject(int id);

    public Project CreateProject(Project entity, string companyName);

    public void UpdateProject(int projectId, Project entity);
    public void UpdateProjectStatus(int projectId, bool status);

    public void DeleteProject(int id);
    IEnumerable<Project> ReadProjectsOfCompany(string company);
    void LinkImageToProject(string fileName, int projectId);
    IEnumerable<Project> ReadProjectsByFlowId(int flowId);
}