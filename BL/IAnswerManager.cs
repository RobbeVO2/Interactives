using IA.Domain;

namespace IA.BL;

public interface IAnswerManager
{
    // ReSharper disable once UnusedMethodReturnValue.Global
    public Answer AddAnswerToQuestion(int questionId, string answerText, Participant user);
    IEnumerable<AnswerSummary> GetAnswersSummary(int questionId);
    IEnumerable<FlowSummary> GetFlowUsage();
    IEnumerable<SubthemeSummary> GetSubthemeUsage();
    IEnumerable<Answer> GetAnswers();
    IEnumerable<Answer> GetAnswersForExport();
    IEnumerable<Answer> GetAnswersWithQuestionAndSubtheme();
}