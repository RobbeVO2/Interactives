using IA.DAL;
using IA.Domain;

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
}