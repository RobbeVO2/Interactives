using IA.Domain;

namespace IA.DAL.EF;

public class SubthemaRepository : ISubthemaRepository
{
    private readonly IaDbContext _context;
    
    public SubthemaRepository(IaDbContext context)
    {
        _context = context;
    }


    public IQueryable<Subtheme> ReadAllSubthemas()
    {
        throw new NotImplementedException();
    }

    public Subtheme ReadSubthema(int id)
    {
        throw new NotImplementedException();
    }

    public Subtheme CreateSubthema(Subtheme entity)
    {
        throw new NotImplementedException();
    }

    public void UpdateSubthema(Subtheme entity)
    {
        throw new NotImplementedException();
    }

    public void DeleteSubthema(int id)
    {
        throw new NotImplementedException();
    }
}