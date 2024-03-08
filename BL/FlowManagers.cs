using IA.DAL;
using IA.Domain;

namespace IA.BL;

public class FlowManager : IManager<Flow>
{
    private readonly IRepository<Flow> _flowRepository;

    public FlowManager(IRepository<Flow> flowRepository)
    {
        _flowRepository = flowRepository;
    }

    public IEnumerable<Flow> GetAll()
    {
        return _flowRepository.GetAll();
    }

    public Flow GetById(int id)
    {
        return _flowRepository.GetById(id);
    }

    public Flow Create(Flow flow)
    {
        return _flowRepository.Add(flow);
    }

    public void Update(Flow flow)
    {
        _flowRepository.Update(flow);
    }

    public void Delete(int id)
    {
        _flowRepository.Delete(id);
    }
}
