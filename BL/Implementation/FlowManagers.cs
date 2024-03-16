using IA.DAL;
using IA.Domain;

namespace IA.BL.Implementation;

public class FlowManager : IFlowManager
{
    private readonly IFlowRepository _flowRepository;

    public FlowManager(IFlowRepository flowRepository)
    {
        _flowRepository = flowRepository;
    }

    public Flow GetFlow(int id)
    {
        return _flowRepository.ReadFlow(id);
    }

    public IQueryable<Flow> GetAllFlows()
    {
        return _flowRepository.ReadAllFlows();
    }

    public void AddFlow(Flow flow)
    {
       _flowRepository.CreateFlow(flow);
    }

    public void UpdateFlow(Flow flow)
    {
        _flowRepository.UpdateFlow(flow);
    }

    public void DeleteFlow(int id)
    {
        _flowRepository.DeleteFlow(id);
    }
    public Flow GetFlowWithSubThemes(int id)
    {
        return _flowRepository.ReadFlowWithSubThemes(id);
    }
}
