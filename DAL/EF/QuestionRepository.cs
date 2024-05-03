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
    
    public IQueryable<Question> ReadAllQuestions()
    {
        return _context.Questions;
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
        var dbQuestion = _context.Questions.Add(entity);
        return dbQuestion.Entity;
    }

    public void UpdateQuestion(Question entity)
    {
        var existingQuestion = ReadQuestion(entity.Id);

        if (existingQuestion == null)
        {
            return;
        }

        var entityProperties = typeof(Question).GetProperties();

        foreach (var prop in entityProperties)
        {
            if (prop.Name == "Id") continue;
            var updatedValue = prop.GetValue(entity);

            prop.SetValue(existingQuestion, updatedValue);
        }
        //_context.SaveChanges(); zou vervangen moeten zijn door de UnitOfWork
    }

    public void DeleteQuestion(int id)
    {
        _context.Questions.Remove(ReadQuestion(id));
        _context.SaveChanges();
    }

    public Question ReadQuestionWithSubThemeAndFlowAndSession(int id)
    {
        return _context.Questions.Include(q => q.Option)
            .Include(q => q.Subtheme)
            .ThenInclude(s => s.Flow)
            .ThenInclude(f => f.Sessions)
            .FirstOrDefault(q => q.Id == id);
    }

    public Question CreateQuestion(Question question)
    {
        var dbQuestion = _context.Questions.Add(question);
        _context.SaveChanges();
        return dbQuestion.Entity;
    }
    
    public int? GetMaxQuestionOrderPlacement()
    {
        return _context.Questions.Max(q => (int?)q.QuestionOrderPlacement);
    }

}