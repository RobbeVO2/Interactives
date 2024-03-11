using IA.DAL;
using IA.Domain;

namespace IA.BL.Implementation;

public class FlowManager : IFlowManager
{
    private readonly IRepository<Flow> _flowRepository;

    public FlowManager(IRepository<Flow> flowRepository)
    {
        _flowRepository = flowRepository;
    }

    public Flow GetFlow(int id)
    {
        return _flowRepository.ReadById(id);
    }

    public IQueryable<Flow> GetAllFlows()
    {
        return _flowRepository.ReadAll();
    }

    public void AddFlow(Flow flow)
    {
       _flowRepository.Create(flow);
    }

    public void UpdateFlow(Flow flow)
    {
        _flowRepository.Update(flow);
    }

    public void DeleteFlow(int id)
    {
        _flowRepository.Delete(id);
    }
}
