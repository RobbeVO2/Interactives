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

    public Subtheme CreateSubTheme(Subtheme entity)
    {
        
        var dbSubtheme = _context.Subthemes.Add(entity);
        return dbSubtheme.Entity;
    }
    
    public IEnumerable<Question> GetQuestionsBySubtheme(int subthemeId)
    {
        return _context.Questions
            .Where(q => q.Subtheme.Id == subthemeId)
            .AsEnumerable();
    }

    public  IEnumerable<Subtheme> ReadAllSubThemes()
    {
        return _context.Subthemes;
    }

    public Subtheme ReadSubTheme(int id)
    {
        return _context.Subthemes.Find(id);
    }

    public Subtheme ReadSubThemeWithFlow(int id)
    {
        return _context.Subthemes.Include(s => s.Flow).SingleOrDefault(s => s.Id == id);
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
    }

    public void DeleteSubTheme(int id)
    {
        _context.Subthemes.Remove(ReadSubTheme(id));
    }

    public Subtheme ReadSubThemeWithQuestions(int id)
    {
        return _context.Subthemes.Include(s => s.Questions).SingleOrDefault(s => s.Id == id);
    }
    
    public void UpdateQuestionOrder(List<int> questionIds)
    {
        var questions = _context.Questions
            .Where(q => questionIds.Contains(q.Id))
            .ToList();

        foreach (var question in questions)
        {
            var newOrder = questionIds.IndexOf(question.Id) + 1;  
            question.QuestionOrderPlacement = newOrder;
        }
    }

    public Subtheme ReadSubThemeWithFlowAndQuestions(int id)
    {
        return _context.Subthemes
            .Include(s => s.Flow)
            .Include(s => s.Questions)
            .SingleOrDefault(s => s.Id == id);
    }

    public void LinkImageToSubTheme(string fileName, int subthemeId)
    {
        var subtheme = _context.Subthemes.Find(subthemeId);
        if (subtheme != null) subtheme.ImageName = fileName;
    }
}