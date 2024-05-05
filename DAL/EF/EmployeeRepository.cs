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

    public Employee CreateEmployee(Employee emp)
    {
        var dbEmp = _ctx.Employees.Add(emp);
        _ctx.SaveChanges();
        return dbEmp.Entity;
    }
}