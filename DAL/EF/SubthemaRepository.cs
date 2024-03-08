using IA.Domain;

namespace IA.DAL.EF;

public class SubthemaRepository : IRepository<Subthema>
{
    private readonly IaDbContext _context;
    
    public SubthemaRepository(IaDbContext context)
    {
        _context = context;
    }


    public IEnumerable<Subthema> GetAll()
    {
        throw new NotImplementedException();
    }

    public Subthema GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Subthema Add(Subthema entity)
    {
        throw new NotImplementedException();
    }

    public void Update(Subthema entity)
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }
}