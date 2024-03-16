using IA.Domain;

namespace IA.BL;

public interface IFlowManager
{
    Flow GetFlow(int id);
    
    IQueryable<Flow> GetAllFlows();
    
    void AddFlow(Flow flow);
    
    void UpdateFlow(Flow flow);
    
    void DeleteFlow(int id);
    public Flow GetFlowWithSubThemes(int id);


}