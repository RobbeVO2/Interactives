using IA.DAL;
using IA.Domain.Question;

namespace IA.BL.Implementation;

public class OptionManager: IOptionManager
{
    private readonly IOptionRepository _repo;
    public OptionManager(IOptionRepository repo)
    {
        _repo = repo;
    }

    public Option GetOption(int id)
    {
        return _repo.ReadOption(id);
    }

    public Option GetOptionWithQuestion(int id)
    {
        return _repo.ReadOptionWithQuestion(id);
    }

    public IEnumerable<Option> GetAllOptions()
    {
        return _repo.ReadAllOptions();
    }
    
    public void AddOption(string text)
    {
        var option = new Option { Text = text };
        _repo.CreateOption(option);
    }
    
    public void AddOption(string text, Question question)
    {
        var option = new Option { Text = text, Question = question};
        _repo.CreateOption(option);
    }
    
    public void AddOption(Option option, Question question)
    {
        var newOption = new Option { Text = option.Text, Question = question};
        _repo.CreateOption(newOption);
    }
    
    public void AddOption(string text, Question question, int nextQuestionId)
    {
        var option = new Option { Text = text, Question = question, NextQuestionId = nextQuestionId};
        _repo.CreateOption(option);
    }

    public void UpdateOption(Option option)
    {
        _repo.UpdateOption(option);
    }

    public void DeleteOption(int id)
    {
        _repo.DeleteOption(id);
    }

    public void UpdateOption(int id, string newText)
    {
        _repo.UpdateOption(id, newText);
    }

    public void LinkQuestionToOption(int questionId, int optionId)
    {
        _repo.LinkQuestionToOption(questionId, optionId);
    }
}