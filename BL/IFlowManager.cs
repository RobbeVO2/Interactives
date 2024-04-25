using IA.Domain;
using IA.Domain.Question;

namespace IA.BL;

public interface IFlowManager
{
    public Flow GetFlow(int? id);
    
    public IQueryable<Flow> GetAllFlows();
    
    public Flow AddFlow(string name, FlowType type);
    public Flow AddFlow(string name, FlowType type, Project project);

    public Flow AddFlowWithSubThemes(string name, FlowType type, IEnumerable<SubTheme> subThemes);
    
    public void UpdateFlow(Flow flow);
    
    public void RemoveFlow(int id);
    public Flow GetFlowWithSubThemesAndQuestions(int id);


}