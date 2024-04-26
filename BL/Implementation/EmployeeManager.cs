using IA.DAL;
using IA.Domain;
using Microsoft.AspNetCore.Identity;

namespace IA.BL.Implementation;

public class EmployeeManager : IEmployeeManager
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeManager(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public Employee GetEmployeeByName(string name)
    {
        return _employeeRepository.ReadEmployeeByName(name);
    }

    public Employee AddEmployee(IdentityUser user, string company)
    {
        return AddEmployee(user.UserName, user.Email, user.PhoneNumber, company);
    }

    public Employee AddEmployee(string userName, string email, string phoneNumber, string company)
    {
        var emp = new Employee { UserName = userName, Email = email, PhoneNumber = phoneNumber, Company = company};
        return _employeeRepository.CreateEmployee(emp);
    }
}