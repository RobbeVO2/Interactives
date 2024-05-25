using IA.Domain;
using IA.Domain.Question;

namespace IA.BL;

public interface IFlowManager
{
    public Flow GetFlow(int? id);
    
    public  IEnumerable<Flow> GetAllFlows();
    
    public Flow AddFlow(string name, FlowType type);
    public Flow AddFlow(string name, FlowType type, Project project);

    public Flow AddFlowWithSubThemes(string name, FlowType type, IEnumerable<Subtheme> subthemes);
    
    public void UpdateFlow(Flow flow);
    public void UpdateFlow(int flowId , String name, FlowType type);
    
    public void RemoveFlow(int id);
    Flow GetFlowWithProject(int id);
    public Flow GetFlowWithSubThemesAndQuestions(int id);
    public  IEnumerable<Flow> GetFlowsOfCompany(string company);
    void LinkImageToFlow(string fileName, int flowId);
}