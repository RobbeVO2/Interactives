using IA.Domain;
using IA.Domain.Question;

namespace IA.DAL;

public interface IAnswerRepository
{
    public IQueryable<Answer> ReadAllAnswers();


    public Answer ReadAnswer(int id);


    public Answer CreateAnswer(Answer entity);

    public void UpdateAnswer(Answer entity);

    public void DeleteAnswer(int id);
    
    public Answer CreateAnswerToOpenQuestion(int questionId, Answer answer);

    public Answer CreateAnswerToMultipleChoiceQuestion(int questionId, Answer answer);
}