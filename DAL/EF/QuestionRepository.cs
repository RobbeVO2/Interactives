using IA.DAL;
using IA.DAL.EF;
using IA.Domain;
using IA.Domain.Question;
using Microsoft.EntityFrameworkCore;

namespace IA.DAL.EF;

public class QuestionRepository : IQuestionRepository
{
    private readonly IaDbContext _context;

    public QuestionRepository(IaDbContext context)
    {
        _context = context;
    }

    // Implementeer hier de CRUD-operaties voor Question
    public IQueryable<Question> ReadAllQuestions()
    {
        throw new NotImplementedException();
    }

    public Question ReadQuestion(int id)
    {
        return _context.Questions.Include(q => q.Option)
            .Include(q => q.Subtheme)
            .ThenInclude(s => s.Flow)
            .FirstOrDefault(q => q.Id == id);
    }

    public Question CreateQuestions(Question entity)
    {
        throw new NotImplementedException();
    }

    public void UpdateQuestion(Question entity)
    {
        throw new NotImplementedException();
    }

    public void DeleteQuestion(int id)
    {
        throw new NotImplementedException();
    }

    public Question ReadQuestionWithSubTheme(int id)
    {
        return _context.Questions.Include(q => q.Option)
            .Include(q => q.Subtheme)
            .ThenInclude(s => s.Flow)
            .FirstOrDefault(q => q.Id == id);
    }
}