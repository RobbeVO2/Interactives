using IA.Domain.Question;

namespace IA.DAL;

public interface IOptionRepository
{
    public IQueryable<Option> ReadAllOptions();

    public Option ReadOptions(int id);

    public Option CreateOption(Option option);

    public void UpdateOption(Option option);

    public void DeleteOption(int id);
}