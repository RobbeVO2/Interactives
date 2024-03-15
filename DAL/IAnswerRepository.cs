using IA.Domain;

namespace IA.DAL;

public interface IAnswerRepository
{
    public IQueryable<Answer> ReadAllAnswers();


    public Answer ReadAnswer(int id);


    public Answer CreateAnswer(Answer entity);

    public void UpdateAnswer(Answer entity);

    public void DeleteAnswer(int id);

}