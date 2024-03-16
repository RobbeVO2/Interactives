using IA.Domain;
using IA.Domain.Question;

namespace IA.BL;

public interface IAnswerManager
{
    Answer GetAnswer(int id);
    
    IQueryable<Answer> GetAllAnswers();
    
    void AddAnswer(Answer answer);
    
    void UpdateAnswer(Answer answer);
    
    void DeleteAnswer(int id);
    
    void AddAnswerToQuestion(int questionId, string answerText);

    void AddAnswerToMultipleChoiceQuestion(int questionId, int answerId);
}