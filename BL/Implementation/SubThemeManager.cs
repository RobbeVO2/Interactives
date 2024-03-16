using IA.DAL;
using IA.Domain;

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

    public IEnumerable<Subtheme> GetAllSubThemes()
    {
        return _subThemeRepository.ReadAllSubThemes();
    }

    public void AddSubTheme(Subtheme subTheme)
    {
        _subThemeRepository.CreateSubTheme(subTheme);
    }

    public void UpdateSubTheme(Subtheme subTheme)
    {
        _subThemeRepository.UpdateSubTheme(subTheme);
    }

    public void DeleteSubTheme(int id)
    {
        _subThemeRepository.DeleteSubTheme(id);
    }

    public Subtheme GetSubThemeWithQuestions(int id)
    {
        return _subThemeRepository.ReadSubThemeWithQuestions(id);
    }
}
