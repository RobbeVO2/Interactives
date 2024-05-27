using IA.Domain.Question;

namespace IA.DAL;

public interface IOptionRepository
{
    public  IEnumerable<Option> ReadAllOptions();

    public Option ReadOption(int id);

    public void CreateOption(Option option);

    public void UpdateOption(Option option);

    public void DeleteOption(int id);
    void UpdateOption(int id, string newText);
    Option ReadOptionWithQuestion(int id);
    void LinkQuestionToOption(int questionId, int optionId);
}