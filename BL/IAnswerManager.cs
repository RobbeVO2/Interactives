using IA.Domain;
using IA.Domain.Question;

namespace IA.BL;

public interface IAnswerManager
{
    public Answer GetAnswer(int id);
    
    public  IEnumerable<Answer> GetAllAnswers();
    
    public Answer UpdateAnswer(Answer answer);
    
    public void DeleteAnswer(int id);
    
    public Answer AddAnswerToQuestion(int questionId, string answerText, Participant user);
    IEnumerable<AnswerSummary> GetAnswersSummary(int questionId);
    IEnumerable<FlowSummary> GetFlowUsage();
    IEnumerable<SubthemeSummary> GetSubthemeUsage();
    IEnumerable<Answer> GetAnswers();
    IEnumerable<Answer> GetAnswersForExport();
    IEnumerable<Answer> GetAnswersWithQuestionAndSubtheme();
}