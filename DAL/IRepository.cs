namespace IA.DAL;

public interface IRepository<T>
{
    IEnumerable<T> ReadAll();
    T ReadById(int id);
    T Create(T entity);
    void Update(T entity);
    void Delete(int id);
}