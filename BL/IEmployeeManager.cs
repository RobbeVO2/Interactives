using IA.Domain;
using Microsoft.AspNetCore.Identity;

namespace IA.BL;

public interface IEmployeeManager
{
    Employee GetEmployeeByName(string name);
    Employee AddEmployee(IdentityUser user, string company);
    Employee AddEmployee(string userName, string email, string phoneNumber, string company);

}