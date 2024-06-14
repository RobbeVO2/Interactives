using IA.Domain;

namespace IA.BL;

public interface IAnswerManager
{
    // ReSharper disable once UnusedMethodReturnValue.Global
    public Answer AddAnswerToQuestion(int questionId, string answerText, Participant user);
    IEnumerable<AnswerSummary> GetAnswersSummary(int questionId);
    IEnumerable<FlowSummary> GetFlowUsage(Company company);
    IEnumerable<SubthemeSummary> GetSubthemeUsage(Company company);
    IEnumerable<Answer> GetAnswers();
    IEnumerable<Answer> GetAnswersForExport(Company company);
    IEnumerable<Answer> GetAnswersWithQuestionAndSubtheme();
    IEnumerable<Answer> GetAnswersWithQuestionAndSubthemeOfCompany(Company company);
    IEnumerable<FlowSummary> GetFlowUsage();
    IEnumerable<SubthemeSummary> GetSubthemeUsage();
    IEnumerable<Answer> GetAnswersForExport();
}