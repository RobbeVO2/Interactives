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
        _context.SaveChanges();
        return dbSubtheme.Entity;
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
        _context.SaveChanges();
    }

    public void DeleteSubTheme(int id)
    {
        _context.Subthemes.Remove(ReadSubTheme(id));
        _context.SaveChanges();
    }

    public Subtheme ReadSubThemeWithQuestions(int id)
    {
        return _context.Subthemes.Include(s => s.Questions).FirstOrDefault(s => s.Id == id);
    }
}