using IA.DAL;
using IA.Domain.Question;

namespace IA.BL;

public interface IOptionManager
{

    public Option GetOption(int id);

    public Option GetOptionWithQuestion(int id);

    public IEnumerable<Option> GetAllOptions();

    public void AddOption(string text);

    public void AddOption(string text, Question question);
    public void AddOption(Option option, Question question);
    
    public void AddOption(string text, Question question, int nextQuestionId);

    public void UpdateOption(Option option);

    public void DeleteOption(int id);
    void UpdateOption(int id, string newText);
    void LinkQuestionToOption(int questionId, int optionId);
}