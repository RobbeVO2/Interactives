using IA.Domain;
using Microsoft.EntityFrameworkCore;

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
        return _ctx.Employees
            .Include(e => e.Company)
            .SingleOrDefault(e => e.UserName == name);
    }

    public Employee CreateEmployee(Employee emp, string companyName)
    {
        var company = _ctx.Companies.SingleOrDefault(c => c.Name == companyName);
        emp.Company = company;
        var dbEmp = _ctx.Employees.Add(emp);
        return dbEmp.Entity;
    }
}