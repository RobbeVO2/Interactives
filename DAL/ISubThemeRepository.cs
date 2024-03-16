using IA.Domain;

namespace IA.DAL;

public interface ISubThemeRepository
{
    public IQueryable<Subtheme> ReadAllSubThemes();

    public Subtheme ReadSubTheme(int id);

    public Subtheme CreateSubTheme(Subtheme entity);

    public void UpdateSubTheme(Subtheme entity);

    public void DeleteSubTheme(int id);
    public Subtheme ReadSubThemeWithQuestions(int id);
}