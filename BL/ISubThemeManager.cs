using IA.Domain;

namespace IA.BL;

public interface ISubThemeManager
{
    Subtheme GetSubTheme(int id);
    
    IQueryable<Subtheme> GetAllSubThemes();
    
    void AddSubTheme(Subtheme subTheme);
    
    void UpdateSubTheme(Subtheme subTheme);
    
    void DeleteSubTheme(int id);
}