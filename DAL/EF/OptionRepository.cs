using IA.Domain.Question;

namespace IA.DAL.EF;

public class OptionRepository : IOptionRepository
{
    public IQueryable<Option> ReadAllOptions()
    {
        throw new NotImplementedException();
    }

    public Option ReadOptions(int id)
    {
        throw new NotImplementedException();
    }

    public Option CreateOption(Option option)
    {
        throw new NotImplementedException();
    }

    public void UpdateOption(Option option)
    {
        throw new NotImplementedException();
    }

    public void DeleteOption(int id)
    {
        throw new NotImplementedException();
    }
}