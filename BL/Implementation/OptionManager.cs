using IA.DAL;
using IA.Domain.Question;

namespace IA.BL.Implementation;

public class OptionManager: IOptionManager
{
    private readonly IOptionRepository _repo;
    public OptionManager(IOptionRepository repo)
    {
        
    }

    public Option GetOption(int id)
    {
        throw new NotImplementedException();
    }

    public IQueryable<Option> GetAllOptions()
    {
        throw new NotImplementedException();
    }

    public void AddOption(Option answer)
    {
        throw new NotImplementedException();
    }

    public void UpdateOption(Option Option)
    {
        throw new NotImplementedException();
    }

    public void DeleteOption(int id)
    {
        throw new NotImplementedException();
    }
}