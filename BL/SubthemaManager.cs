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
        return _subthemaRepository.GetAll();
    }

    public Subthema GetById(int id)
    {
        return _subthemaRepository.GetById(id);
    }

    public Subthema Create(Subthema subthema)
    {
        return _subthemaRepository.Add(subthema);
    }

    public void Update(Subthema subthema)
    {
        _subthemaRepository.Update(subthema);
    }

    public void Delete(int id)
    {
        _subthemaRepository.Delete(id);
    }
}
