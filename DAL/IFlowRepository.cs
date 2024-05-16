using IA.Domain;

namespace IA.DAL;

public interface IFlowRepository
{
    public  IEnumerable<Flow> ReadAllFlows();
    public  IEnumerable<Flow> ReadAllFlowsWithProject();

    public Flow ReadFlow(int id);

    public Flow CreateFlow(Flow entity);

    public void UpdateFlow(Flow entity);
    public void UpdateFlow(int flowId, Flow entity);

    public void DeleteFlow(int id);
    public Flow ReadFlowWithSubThemesAndQuestions(int id);
    IEnumerable<Flow> ReadFlowsOfCompany(string company);
}