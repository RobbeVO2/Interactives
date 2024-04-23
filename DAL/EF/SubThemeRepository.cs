using IA.Domain;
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
        _context.SaveChanges();
        return dbSubTheme.Entity;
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
        _context.SaveChanges();
    }

    public void DeleteSubTheme(int id)
    {
        _context.SubThemes.Remove(ReadSubTheme(id));
        _context.SaveChanges();
    }

    public SubTheme ReadSubThemeWithQuestions(int id)
    {
        return _context.SubThemes.Include(s => s.Questions).FirstOrDefault(s => s.Id == id);
    }
}