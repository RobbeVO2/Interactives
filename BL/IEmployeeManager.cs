using IA.Domain;
using Microsoft.AspNetCore.Identity;

namespace IA.BL;

public interface IEmployeeManager
{
    Employee GetEmployeeByName(string name);
    Employee AddEmployee(IdentityUser user, string company);
   
}