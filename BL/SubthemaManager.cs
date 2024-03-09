using IA.DAL;
using IA.Domain;

namespace IA.BL;

public class SubthemaManager : ISubthemaManager
{
    private readonly IRepository<Subthema> _subthemaRepository;

    public SubthemaManager(IRepository<Subthema> subthemaRepository)
    {
        _subthemaRepository = subthemaRepository;
    }
    
    public Subthema GetSubthema(int id)
    {
        return _subthemaRepository.ReadById(id);
    }

    public IQueryable<Subthema> GetAllSubthemas()
    {
        return _subthemaRepository.ReadAll();
    }

    public void AddSubthema(Subthema subthema)
    {
        _subthemaRepository.Create(subthema);
    }

    public void UpdateSubthema(Subthema subthema)
    {
        _subthemaRepository.Update(subthema);
    }

    public void DeleteSubthema(int id)
    {
        _subthemaRepository.Delete(id);
    }
}
