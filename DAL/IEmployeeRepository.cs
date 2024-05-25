using IA.Domain;

namespace IA.DAL;

public interface IEmployeeRepository
{
    Employee ReadEmployeeByName(string name);
    Employee CreateEmployee(Employee emp, string companyName);
}