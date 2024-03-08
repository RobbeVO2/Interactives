namespace IA.BL;
public interface IManager<T>
{
    IEnumerable<T> GetAll();
    T GetById(int id);
    T Create(T entity);
    void Update(T entity);
    void Delete(int id);
    Task<T> GetNextQuestion();
    void ProcessAnswer(int questionId, int answerId);
}
