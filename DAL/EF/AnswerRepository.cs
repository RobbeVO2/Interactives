using IA.Domain;

namespace IA.DAL.EF;

public class AnswerRepository : IAnswerRepository
{
    private readonly IaDbContext _context;
    
    public AnswerRepository(IaDbContext context)
    {
        _context = context;
    }
    public IQueryable<Answer> ReadAllAnswers()
    {
        throw new NotImplementedException();
    }

    public Answer ReadAnswer(int id)
    {
        throw new NotImplementedException();
    }

    public Answer CreateAnswer(Answer entity)
    {
        throw new NotImplementedException();
    }

    public void UpdateAnswer(Answer entity)
    {
        throw new NotImplementedException();
    }

    public void DeleteAnswer(int id)
    {
        throw new NotImplementedException();
    }
}