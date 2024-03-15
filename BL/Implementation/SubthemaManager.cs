using IA.DAL;
using IA.Domain;

namespace IA.BL.Implementation;

public class SubthemaManager : ISubthemaManager
{
    private readonly IRepository<Subtheme> _subthemaRepository;

    public SubthemaManager(IRepository<Subtheme> subthemaRepository)
    {
        _subthemaRepository = subthemaRepository;
    }
    
    public Subtheme GetSubthema(int id)
    {
        return _subthemaRepository.ReadById(id);
    }

    public IQueryable<Subtheme> GetAllSubthemas()
    {
        return _subthemaRepository.ReadAll();
    }

    public void AddSubthema(Subtheme subtheme)
    {
        _subthemaRepository.Create(subtheme);
    }

    public void UpdateSubthema(Subtheme subtheme)
    {
        _subthemaRepository.Update(subtheme);
    }

    public void DeleteSubthema(int id)
    {
        _subthemaRepository.Delete(id);
    }
}
