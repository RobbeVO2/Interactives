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


    public IQueryable<SubTheme> ReadAllSubThemes()
    {
        return _context.SubThemes;
    }

    public SubTheme ReadSubTheme(int id)
    {
        return _context.SubThemes.Find(id);
    }

    public SubTheme CreateSubTheme(SubTheme entity)
    {
        
        var dbSubTheme = _context.SubThemes.Add(entity);
        //_context.SaveChanges();
        return dbSubTheme.Entity;
    }
    
    public void UpdateSubTheme(int subThemeId, SubTheme entity)
    {
        var existingSubTheme = _context.SubThemes.Find(subThemeId);

        if (existingSubTheme != null)
        {
            existingSubTheme.Title = entity.Title;
            existingSubTheme.Description = entity.Description;
        }
    }

    public void UpdateSubTheme(SubTheme entity)
    {
        var existingSubTheme = ReadSubTheme(entity.Id);

        if (existingSubTheme == null)
        {
            return;
        }

        var entityProperties = typeof(SubTheme).GetProperties();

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
        _context.SubThemes.Remove(ReadSubTheme(id));
        //_context.SaveChanges(); zou vervangen moeten zijn door de UnitOfWork
    }

    public SubTheme ReadSubThemeWithQuestions(int id)
    {
        return _context.SubThemes.Include(s => s.Questions).FirstOrDefault(s => s.Id == id);
    }
    
    public IEnumerable<Question> GetQuestionsBySubTheme(int subThemeId)
    {
        return _context.Questions
            .Where(q => q.SubTheme.Id == subThemeId)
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