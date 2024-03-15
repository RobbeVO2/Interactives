using IA.Domain;

namespace IA.BL;

public interface IAnswerManager
{
    Answer GetAnswer(int id);
    
    IQueryable<Answer> GetAllAnswers();
    
    void AddAnswer(Answer answer);
    
    void UpdateAnswer(Answer answer);
    
    void DeleteAnswer(int id);
    
}