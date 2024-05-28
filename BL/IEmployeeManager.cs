using IA.Domain;
using Microsoft.AspNetCore.Identity;

namespace IA.BL;

public interface IEmployeeManager
{
    Employee GetEmployeeByName(string name);
    // ReSharper disable once UnusedMethodReturnValue.Global
    Employee AddEmployee(IdentityUser user, string company);
   
}