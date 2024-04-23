using IA.Domain;
using IA.Domain.Question;

namespace IA.BL;

public interface ISubThemeManager
{
    public SubTheme GetSubTheme(int id);
    
    public IEnumerable<SubTheme> GetAllSubThemes();

    public SubTheme AddSubTheme(string description, string title, IEnumerable<Question> questions, Flow flow);

    public SubTheme AddSubTheme(string description, string title, Flow flow);

    public SubTheme AddSubTheme(string description, string title);

    public SubTheme AddSubTheme(string title, IEnumerable<Question> questions, Flow flow);

    public SubTheme AddSubTheme(string title, Flow flow);

    public SubTheme AddSubTheme(string title);
    
    public void UpdateSubTheme(SubTheme subTheme);
    public void UpdateSubTheme(int subThemeId, SubTheme subtheme);
    
    public void RemoveSubTheme(int id);
    public SubTheme GetSubThemeWithQuestions(int id);
    
    public IEnumerable<Question> GetQuestionsBySubTheme(int subthemeId);
    
    void ChangeQuestionOrder(List<int> questionIds);

    
}