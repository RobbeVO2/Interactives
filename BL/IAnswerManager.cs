using IA.Domain;
using IA.Domain.Question;

namespace IA.BL;

public interface IAnswerManager
{
    public Answer GetAnswer(int id);
    
    public IQueryable<Answer> GetAllAnswers();
    
    public void AddAnswer(string answerText);
    
    public void UpdateAnswer(Answer answer);
    
    public void DeleteAnswer(int id);
    
    public Answer AddAnswerToQuestion(int questionId, string answerText);

    public Answer AddAnswerToMultipleChoiceQuestion(int questionId, int answerId);
}