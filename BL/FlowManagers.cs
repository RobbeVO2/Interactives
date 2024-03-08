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
        return _flowRepository.ReadAll();
    }

    public Flow GetById(int id)
    {
        return _flowRepository.ReadById(id);
    }

    public Flow Create(Flow flow)
    {
        return _flowRepository.Create(flow);
    }

    public void Update(Flow flow)
    {
        _flowRepository.Update(flow);
    }

    public void Delete(int id)
    {
        _flowRepository.Delete(id);
    }

    public Task<Flow> GetNextQuestion()
    {
        throw new NotImplementedException();
    }

    public void ProcessAnswer(int questionId, int answerId)
    {
        throw new NotImplementedException();
    }
}
