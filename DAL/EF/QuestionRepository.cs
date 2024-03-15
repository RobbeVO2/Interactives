using IA.Domain.Question;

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
        return _context.Questions.Find(id);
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
}