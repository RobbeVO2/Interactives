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
    
    public void CreateAnswerToOpenQuestion(int questionId, string answerText);

    void CreateAnswerToMultipleChoiceQuestion(int questionId, int answerId);
}