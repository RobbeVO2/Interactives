using IA.Domain;
using IA.Domain.Question;
using Microsoft.AspNetCore.Identity;

namespace IA.BL;

public interface IAnswerManager
{
    public Answer GetAnswer(int id);
    
    public IQueryable<Answer> GetAllAnswers();
    
    public void UpdateAnswer(Answer answer);
    
    public void DeleteAnswer(int id);
    
    public Answer AddAnswerToQuestion(int questionId, string answerText, IdentityUser user);

}