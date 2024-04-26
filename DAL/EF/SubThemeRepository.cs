using IA.Domain;
using IA.Domain.Question;
using Microsoft.EntityFrameworkCore;

namespace IA.DAL.EF;

public class SubThemeRepository : ISubThemeRepository
{
    private readonly IaDbContext _context;
    
    public SubThemeRepository(IaDbContext context)
    {
        _context = context;
    }


    public IQueryable<Subtheme> ReadAllSubThemes()
    {
        return _context.Subthemes;
    }

    public Subtheme ReadSubTheme(int id)
    {
        return _context.Subthemes.Find(id);
    }

    public Subtheme CreateSubTheme(Subtheme entity)
    {
        
        var dbSubtheme = _context.Subthemes.Add(entity);
        //_context.SaveChanges(); zou vervangen moeten zijn door de UnitOfWork
        return dbSubtheme.Entity;
    }

    public void UpdateSubTheme(int subThemeId, Subtheme entity)
    {
        var existingSubTheme = _context.Subthemes.Find(subThemeId);

        if (existingSubTheme != null)
        {
            existingSubTheme.Title = entity.Title;
            existingSubTheme.Description = entity.Description;
        }
    }

    public void UpdateSubTheme(Subtheme entity)
    {
        var existingSubTheme = ReadSubTheme(entity.Id);

        if (existingSubTheme == null)
        {
            return;
        }

        var entityProperties = typeof(Subtheme).GetProperties();

        foreach (var prop in entityProperties)
        {
            if (prop.Name == "Id") continue;
            var updatedValue = prop.GetValue(entity);

            prop.SetValue(existingSubTheme, updatedValue);
        }
        //_context.SaveChanges(); zou vervangen moeten zijn door de UnitOfWork
    }

    public void DeleteSubTheme(int id)
    {
        _context.Subthemes.Remove(ReadSubTheme(id));
        //_context.SaveChanges(); zou vervangen moeten zijn door de UnitOfWork
    }

    public Subtheme ReadSubThemeWithQuestions(int id)
    {
        return _context.Subthemes.Include(s => s.Questions).FirstOrDefault(s => s.Id == id);
    }
    
    public IEnumerable<Question> GetQuestionsBySubtheme(int subthemeId)
    {
        return _context.Questions
            .Where(q => q.Subtheme.Id == subthemeId)
            .AsEnumerable();
    }
    
    public void UpdateQuestionOrder(List<int> questionIds)
    {
        // Fetch all questions that match the provided IDs
        var questions = _context.Questions
            .Where(q => questionIds.Contains(q.Id))
            .ToList();

        // Update the QuestionOrderPlacement based on the index in the questionIds list
        foreach (var question in questions)
        {
            var newOrder = questionIds.IndexOf(question.Id) + 1;  // Ensure the order starts at 1
            question.QuestionOrderPlacement = newOrder;
        }

        _context.SaveChanges();
    }


}