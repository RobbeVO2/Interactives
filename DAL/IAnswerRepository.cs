using IA.Domain;

namespace IA.DAL;

public interface IAnswerRepository
{
    public IEnumerable<Answer> ReadAllAnswers();


    public Answer ReadAnswer(int id);



    public Answer UpdateAnswer(Answer entity);

    public void DeleteAnswer(int id);

    public Answer CreateAnswerToQuestion(Answer answer);
    IEnumerable<AnswerSummary> ReadAnswersSummary(int questionId);
    IEnumerable<Answer> GetAnswersWithQuestionAndSubtheme();
    IEnumerable<FlowSummary> ReadFlowUsage(Company company);
    IEnumerable<SubthemeSummary> ReadSubthemeUsage(Company company);
    IEnumerable<Answer> ReadAnswersForExport(Company company);
    IEnumerable<Answer> GetAnswersWithQuestionAndSubthemeOfCompany(Company company);
    IEnumerable<FlowSummary> ReadFlowUsage();
    IEnumerable<SubthemeSummary> ReadSubthemeUsage();
    IEnumerable<Answer> ReadAnswersForExport();
}