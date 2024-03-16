using IA.Domain;

namespace IA.BL;

public interface ISubThemeManager
{
    Subtheme GetSubTheme(int id);
    
    IEnumerable<Subtheme> GetAllSubThemes();
    
    void AddSubTheme(Subtheme subtheme);
    
    void UpdateSubTheme(Subtheme subtheme);
    
    void DeleteSubTheme(int id);
    Subtheme GetSubThemeWithQuestions(int id);
}