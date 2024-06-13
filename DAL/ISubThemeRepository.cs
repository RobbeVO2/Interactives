using IA.Domain;
using IA.Domain.Question;

namespace IA.DAL;

public interface ISubThemeRepository
{
    public IEnumerable<Subtheme> ReadAllSubThemes();

    public Subtheme ReadSubTheme(int id);

    public Subtheme ReadSubThemeWithFlow(int id);

    public Subtheme CreateSubTheme(Subtheme entity);

    public void UpdateSubTheme(int subThemeId, Subtheme entity);
    

    public void DeleteSubTheme(int id);
    public Subtheme ReadSubThemeWithQuestions(int id);

    public IEnumerable<Question> GetQuestionsBySubtheme(int subthemeId);

    void UpdateQuestionOrder(List<int> questionIds);

    Subtheme ReadSubThemeWithFlowAndQuestions(int id);
    void LinkImageToSubTheme(string fileName, int subthemeId);
    IEnumerable<Subtheme> ReadSubThemesByFlowId(int flowId);
}