using IA.Domain;
using IA.Domain.Question;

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
    
    public void CreateAnswerToQuestion(Answer answer)
    {
        _context.Answers.Add(answer);
        
        _context.SaveChanges();
    }
    
}