using IA.Domain.Question;

namespace IA.BL;

public interface IOptionManager
{
    public Option GetOption(int id);

    public Option GetOptionWithQuestion(int id);

    public void AddOption(string text, Question question);
    

    public void DeleteOption(int id);
    void UpdateOption(int id, string newText);
    void LinkQuestionToOption(int questionId, int optionId);
}