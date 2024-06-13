using IA.Domain;

namespace IA.DAL;

public interface IFlowRepository
{
    public IEnumerable<Flow> ReadAllFlows();

    public Flow ReadFlow(int id);

    public Flow CreateFlow(Flow entity);

    public void UpdateFlow(int flowId, Flow entity);

    public void DeleteFlow(int id);
    public Flow ReadFlowWithSubThemesAndQuestions(int id);
    IEnumerable<Flow> ReadFlowsOfCompany(string company);
    void LinkImageToFlow(string fileName, int flowId);
    Flow ReadFlowWithProject(int id);
    void SwitchContactCollection(int flowId);
    IEnumerable<Flow> ReadFlowsByProjectId(int projectId);
    IEnumerable<Flow> ReadFlowsBySubthemeId(int subthemeId);
}