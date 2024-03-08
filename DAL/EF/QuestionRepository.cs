using IA.DAL;
using IA.DAL.EF;
using IA.Domain;

public class QuestionRepository : IRepository<Question>
{
    private readonly IaDbContext _context;
    
    public QuestionRepository(IaDbContext context)
    {
        _context = context;
    }

    // Implementeer hier de CRUD-operaties voor Question
    public IEnumerable<Question> GetAll()
    {
        throw new NotImplementedException();
    }

    public Question GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Question Add(Question entity)
    {
        throw new NotImplementedException();
    }

    public void Update(Question entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }
}