using IA.DAL;
using IA.Domain;

namespace IA.BL;

public class SubthemaManager : IManager<Subthema>
{
    private readonly IRepository<Subthema> _subthemaRepository;

    public SubthemaManager(IRepository<Subthema> subthemaRepository)
    {
        _subthemaRepository = subthemaRepository;
    }

    public IEnumerable<Subthema> GetAll()
    {
        return _subthemaRepository.ReadAll();
    }

    public Subthema GetById(int id)
    {
        return _subthemaRepository.ReadById(id);
    }

    public Subthema Create(Subthema subthema)
    {
        return _subthemaRepository.Create(subthema);
    }

    public void Update(Subthema subthema)
    {
        _subthemaRepository.Update(subthema);
    }

    public void Delete(int id)
    {
        _subthemaRepository.Delete(id);
    }

    public Task<Subthema> GetNextQuestion()
    {
        throw new NotImplementedException();
    }

    public void ProcessAnswer(int questionId, int answerId)
    {
        throw new NotImplementedException();
    }
}
