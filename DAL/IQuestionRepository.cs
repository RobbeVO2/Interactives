using IA.Domain.Question;

namespace IA.DAL;

public interface IQuestionRepository
{
    public IEnumerable<Question> ReadAllQuestions();

    public Question ReadQuestion(int id);



    public void DeleteQuestion(int id);
    Question ReadQuestionWithSubThemeAndFlowAndSession(int id);
    Question CreateQuestion(Question question);

    int? GetMaxQuestionOrderPlacement();

    Question LinkImageToQuestion(string fileName, int questionId);

}