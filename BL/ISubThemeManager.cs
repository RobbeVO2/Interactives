using IA.Domain;
using IA.Domain.Question;

namespace IA.BL;

public interface ISubThemeManager
{
    public Subtheme GetSubTheme(int id);
    
    public Subtheme GetSubThemeWithFlow(int id);
    
    public IEnumerable<Subtheme> GetAllSubThemes();

    public Subtheme AddSubTheme(string description, string title, IEnumerable<Question> questions, Flow flow);

    public Subtheme AddSubTheme(string description, string title, Flow flow);

    public Subtheme AddSubTheme(string description, string title);

    public Subtheme AddSubTheme(string title, IEnumerable<Question> questions, Flow flow);

    public Subtheme AddSubTheme(string title, Flow flow);

    public Subtheme AddSubTheme(string title);
    
    public void UpdateSubTheme(Subtheme subtheme);
    public void UpdateSubTheme(int subThemeId, Subtheme subtheme);
    
    public void RemoveSubTheme(int id);
    public Subtheme GetSubThemeWithQuestions(int id);
    public Subtheme GetSubThemeWithFlowAndQuestions(int id);
    
    public IEnumerable<Question> GetQuestionsBySubtheme(int subthemeId);
    
    void ChangeQuestionOrder(List<int> questionIds);
    void LinkImageToSubTheme(string fileName, int subthemeId);
}