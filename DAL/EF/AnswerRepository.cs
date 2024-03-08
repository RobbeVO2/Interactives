using IA.Domain;

namespace IA.DAL.EF;

public class AnswerRepository : IRepository<Answer>
{
    private readonly IaDbContext _context;
    
    public AnswerRepository(IaDbContext context)
    {
        _context = context;
    }
    public IEnumerable<Answer> ReadAll()
    {
        throw new NotImplementedException();
    }

    public Answer ReadById(int id)
    {
        throw new NotImplementedException();
    }

    public Answer Create(Answer entity)
    {
        throw new NotImplementedException();
    }

    public void Update(Answer entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }
}