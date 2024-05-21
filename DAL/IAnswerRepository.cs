using IA.Domain;
using IA.Domain.Question;

namespace IA.DAL;

public interface IAnswerRepository
{
    public  IEnumerable<Answer> ReadAllAnswers();


    public Answer ReadAnswer(int id);


    public Answer CreateAnswer(Answer entity);

    public Answer UpdateAnswer(Answer entity);

    public void DeleteAnswer(int id);
    
    public Answer CreateAnswerToQuestion(Answer answer);
    IEnumerable<AnswerSummary> ReadAnswersSummary(int questionId);
    IEnumerable<Answer> GetAnswersWithQuestionAndSubtheme();
    IEnumerable<FlowSummary> ReadFlowUsage();
    IEnumerable<SubthemeSummary> ReadSubthemeUsage();
    IEnumerable<Answer> ReadAnsweredQuestions();
    IEnumerable<Answer> ReadAnswersForExport();
}