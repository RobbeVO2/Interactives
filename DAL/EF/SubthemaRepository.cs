using IA.Domain;

namespace IA.DAL.EF;

public class SubthemaRepository : IRepository<Subtheme>
{
    private readonly IaDbContext _context;
    
    public SubthemaRepository(IaDbContext context)
    {
        _context = context;
    }


    public IQueryable<Subtheme> ReadAll()
    {
        throw new NotImplementedException();
    }

    public Subtheme ReadById(int id)
    {
        throw new NotImplementedException();
    }

    public Subtheme Create(Subtheme entity)
    {
        throw new NotImplementedException();
    }

    public void Update(Subtheme entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }
}