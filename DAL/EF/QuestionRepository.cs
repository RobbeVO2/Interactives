using IA.DAL;
using IA.DAL.EF;
using IA.Domain;

namespace IA.DAL.EF;

public class QuestionRepository : IRepository<Question>
{
    private readonly IaDbContext _context;
    
    public QuestionRepository(IaDbContext context)
    {
        _context = context;
    }

    // Implementeer hier de CRUD-operaties voor Question
    public IEnumerable<Question> ReadAll()
    {
        throw new NotImplementedException();
    }

    public Question ReadById(int id)
    {
        throw new NotImplementedException();
    }

    public Question Create(Question entity)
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