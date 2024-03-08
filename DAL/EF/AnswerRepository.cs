using IA.Domain;

namespace IA.DAL.EF;

public class AnswerRepository : IRepository<Answer>
{
    private readonly IaDbContext _context;
    
    public AnswerRepository(IaDbContext context)
    {
        _context = context;
    }
    public IEnumerable<Answer> GetAll()
    {
        throw new NotImplementedException();
    }

    public Answer GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Answer Add(Answer entity)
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