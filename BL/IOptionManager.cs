using IA.DAL;
using IA.Domain.Question;

namespace IA.BL;

public interface IOptionManager
{

    public Option GetOption(int id);

    public IQueryable<Option> GetAllOptions();

    public void AddOption(Option answer);

    public void UpdateOption(Option Option);

    public void DeleteOption(int id);

}