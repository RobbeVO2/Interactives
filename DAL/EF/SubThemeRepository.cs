using IA.Domain;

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
        throw new NotImplementedException();
    }

    public Subtheme ReadSubTheme(int id)
    {
        throw new NotImplementedException();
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
}