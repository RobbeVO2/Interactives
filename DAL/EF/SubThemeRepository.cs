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
        throw new NotImplementedException();
    }

    public void UpdateSubTheme(Subtheme entity)
    {
        throw new NotImplementedException();
    }

    public void DeleteSubTheme(int id)
    {
        throw new NotImplementedException();
    }

    public Subtheme ReadSubThemeWithQuestions(int id)
    {
        return _context.Subthemes.Include(s => s.Questions).FirstOrDefault(s => s.Id == id);
    }
}