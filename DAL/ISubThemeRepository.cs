using IA.Domain;
using IA.Domain.Question;

namespace IA.DAL;

public interface ISubThemeRepository
{
    public IQueryable<SubTheme> ReadAllSubThemes();

    public SubTheme ReadSubTheme(int id);

    public SubTheme CreateSubTheme(SubTheme entity);

    public void UpdateSubTheme(SubTheme entity);
    
    public void UpdateSubTheme(int subThemeId, SubTheme entity);
    
    public void DeleteSubTheme(int id);
    
    public SubTheme ReadSubThemeWithQuestions(int id);

    public IEnumerable<Question> GetQuestionsBySubTheme(int subThemeId);
    
    void UpdateQuestionOrder(List<int> questionIds);

}