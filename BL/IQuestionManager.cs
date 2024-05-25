using IA.Domain;
using IA.Domain.Question;

namespace IA.BL;

public interface IQuestionManager
{
    Question GetQuestion(int id);
    
    IEnumerable<Question> GetAllQuestions();
    
    void AddQuestion(Question question);
    Question AddQuestion(Question question, Subtheme subtheme);
    
    void UpdateQuestion(Question question);
    
    void DeleteQuestion(int id);
    
    Task<Question> GetNextQuestion();
    
    void ProcessAnswer(int questionId, int answerId);
    void AddRangeQuestion(RangeQuestion rangeQuestion);
    Question GetQuestionWithSubThemeAndFlowAndSession(int id);
    IEnumerable<Question> GetDataQuestions();
    Question LinkImageToQuestion(string fileName, int questionId);
    IEnumerable<Question> GetQuestionsForData();
}