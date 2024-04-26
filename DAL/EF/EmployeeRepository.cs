using IA.Domain;

namespace IA.DAL.EF;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly IaDbContext _ctx;

    public EmployeeRepository(IaDbContext ctx)
    {
        _ctx = ctx;
    }

    public Employee ReadEmployeeByName(string name)
    {
        return _ctx.Employees.SingleOrDefault(e => e.UserName == name);
    }
}