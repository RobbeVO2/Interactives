using IA.Domain;
using IA.Domain.Question;

namespace IA.DAL;

public interface IQuestionRepository
{
    public  IEnumerable<Question> ReadAllQuestions();

    public Question ReadQuestion(int id);

    public Question CreateQuestions(Question entity);
    public void UpdateQuestion(Question entity);

    public void DeleteQuestion(int id);
    Question ReadQuestionWithSubThemeAndFlowAndSession(int id);
    Question CreateQuestion(Question question);

    int? GetMaxQuestionOrderPlacement();
    IEnumerable<Question> ReadDataQuestions();
    Question LinkImageToQuestion(string fileName, int questionId);
    IEnumerable<Question> ReadQuestionsForData();
}