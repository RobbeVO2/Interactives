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
    
    public Subtheme GetSubTheme(int id)
    {
        return _subThemeRepository.ReadSubTheme(id);
    }
    
    public Subtheme GetSubThemeWithFlow(int id)
    {
        return _subThemeRepository.ReadSubThemeWithFlow(id);
    }

    public IEnumerable<Subtheme> GetAllSubThemes()
    {
        return _subThemeRepository.ReadAllSubThemes();
    }

    public Subtheme AddSubTheme(string description, string title, IEnumerable<Question> questions, Flow flow)
    {
        var subTheme = new Subtheme { Title = title, Description = description, Questions = questions, Flow = flow };
        return _subThemeRepository.CreateSubTheme(subTheme);
    }
    
    public Subtheme AddSubTheme(string description, string title, Flow flow)
    {
        var subTheme = new Subtheme { Title = title, Description = description, Flow = flow };
        return _subThemeRepository.CreateSubTheme(subTheme);
    }
    
    public Subtheme AddSubTheme(string description, string title)
    {
        var subTheme = new Subtheme { Title = title, Description = description };
        return _subThemeRepository.CreateSubTheme(subTheme);
    }
    
    public Subtheme AddSubTheme(string title, IEnumerable<Question> questions, Flow flow)
    {
        var subTheme = new Subtheme { Title = title, Questions = questions, Flow = flow };
        return _subThemeRepository.CreateSubTheme(subTheme);
    }
    
    public Subtheme AddSubTheme(string title, Flow flow)
    {
        var subTheme = new Subtheme { Title = title, Flow = flow };
        return _subThemeRepository.CreateSubTheme(subTheme);
    }
    
    public Subtheme AddSubTheme(string title)
    {
        var subTheme = new Subtheme { Title = title };
        return _subThemeRepository.CreateSubTheme(subTheme);
    }

    public void UpdateSubTheme(Subtheme subTheme)
    {
        _subThemeRepository.UpdateSubTheme(subTheme);
    }
    public void UpdateSubTheme(int subThemeId, Subtheme subTheme)
    {
        _subThemeRepository.UpdateSubTheme(subThemeId ,subTheme);
    }

    public void RemoveSubTheme(int id)
    {
        _subThemeRepository.DeleteSubTheme(id);
    }

    public Subtheme GetSubThemeWithQuestions(int id)
    {
        return _subThemeRepository.ReadSubThemeWithQuestions(id);
    }

    public Subtheme GetSubThemeWithFlowAndQuestions(int id)
    {
        return _subThemeRepository.ReadSubThemeWithFlowAndQuestions(id);
    }

    public IEnumerable<Question> GetQuestionsBySubtheme(int subthemeId)
    {
        return _subThemeRepository.GetQuestionsBySubtheme(subthemeId);
    }

    public void ChangeQuestionOrder(List<int> questionIds)
    {
        _subThemeRepository.UpdateQuestionOrder(questionIds);
    }

    public void LinkImageToSubTheme(string fileName, int subthemeId)
    {
        _subThemeRepository.LinkImageToSubTheme(fileName, subthemeId);
    }
}
