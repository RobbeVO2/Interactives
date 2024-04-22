using Microsoft.AspNetCore.Identity;

namespace IA.DAL;

public interface IUserRepository
{
    IdentityUser GetUserById(string id);
    IdentityUser GetUserByName(string name);
    void RemoveUser(IdentityUser user);
    IdentityUser CreateUser(IdentityUser user);
    void RemoveUserAndNullifyReferences(IdentityUser user);
}