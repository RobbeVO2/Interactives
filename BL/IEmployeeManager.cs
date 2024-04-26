using IA.Domain;

namespace IA.BL;

public interface IEmployeeManager
{
    Employee GetEmployeeByName(string name);
}