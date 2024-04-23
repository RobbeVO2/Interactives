using IA.Domain;
using IA.Domain.Question;

namespace IA.BL;

public interface IQuestionManager
{
    Question GetQuestion(int id);
    
    IQueryable<Question> GetAllQuestions();
    
    void AddQuestion(Question question);
    Question AddQuestion(Question question, SubTheme subtheme);
    
    void UpdateQuestion(Question question);
    
    void DeleteQuestion(int id);
    
    Task<Question> GetNextQuestion();
    
    void ProcessAnswer(int questionId, int answerId);
    void AddRangeQuestion(RangeQuestion rangeQuestion);
    Question GetQuestionWithSubThemeAndFlow(int id);
}