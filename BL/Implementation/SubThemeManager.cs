using IA.DAL;
using IA.Domain;
using IA.Domain.Question;

namespace IA.BL.Implementation;

public class SubThemeManager : ISubThemeManager
{
    private readonly ISubThemeRepository _subThemeRepository;

    public SubThemeManager(ISubThemeRepository subThemeRepository)
    {
        _subThemeRepository = subThemeRepository;
    }
    
    public SubTheme GetSubTheme(int id)
    {
        return _subThemeRepository.ReadSubTheme(id);
    }

    public IEnumerable<SubTheme> GetAllSubThemes()
    {
        return _subThemeRepository.ReadAllSubThemes();
    }

    public SubTheme AddSubTheme(string description, string title, IEnumerable<Question> questions, Flow flow)
    {
        var subTheme = new SubTheme { Title = title, Description = description, Questions = questions, Flow = flow };
        return _subThemeRepository.CreateSubTheme(subTheme);
    }
    
    public SubTheme AddSubTheme(string description, string title, Flow flow)
    {
        var subTheme = new SubTheme { Title = title, Description = description, Flow = flow };
        return _subThemeRepository.CreateSubTheme(subTheme);
    }
    
    public SubTheme AddSubTheme(string description, string title)
    {
        var subTheme = new SubTheme { Title = title, Description = description };
        return _subThemeRepository.CreateSubTheme(subTheme);
    }
    
    public SubTheme AddSubTheme(string title, IEnumerable<Question> questions, Flow flow)
    {
        var subTheme = new SubTheme { Title = title, Questions = questions, Flow = flow };
        return _subThemeRepository.CreateSubTheme(subTheme);
    }
    
    public SubTheme AddSubTheme(string title, Flow flow)
    {
        var subTheme = new SubTheme { Title = title, Flow = flow };
        return _subThemeRepository.CreateSubTheme(subTheme);
    }
    
    public SubTheme AddSubTheme(string title)
    {
        var subTheme = new SubTheme { Title = title };
        return _subThemeRepository.CreateSubTheme(subTheme);
    }

    public void UpdateSubTheme(SubTheme subTheme)
    {
        _subThemeRepository.UpdateSubTheme(subTheme);
    }
    public void UpdateSubTheme(int subThemeId, SubTheme subTheme)
    {
        _subThemeRepository.UpdateSubTheme(subThemeId ,subTheme);
    }

    public void RemoveSubTheme(int id)
    {
        _subThemeRepository.DeleteSubTheme(id);
    }

    public SubTheme GetSubThemeWithQuestions(int id)
    {
        return _subThemeRepository.ReadSubThemeWithQuestions(id);
    }

    public IEnumerable<Question> GetQuestionsBySubTheme(int subthemeId)
    {
        return _subThemeRepository.GetQuestionsBySubTheme(subthemeId);
    }

    public void ChangeQuestionOrder(List<int> questionIds)
    {
        _subThemeRepository.UpdateQuestionOrder(questionIds);
    }
}
