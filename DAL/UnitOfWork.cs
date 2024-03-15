using IA.DAL.EF;

namespace IA.DAL;

public class UnitOfWork
{
    private readonly IaDbContext _context;

    public UnitOfWork(IaDbContext context)
    {
        _context = context;
    }

    public void StartTransaction()
    {
        _context.Database.BeginTransaction();
    }

    public void Commit()
    {
        _context.SaveChanges();
        _context.Database.CommitTransaction();
    }
}