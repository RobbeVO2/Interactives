using Microsoft.AspNetCore.Identity;

namespace IA.BL;

public interface IUserManager
{
    IdentityUser GetUserById(string id);
    
    IdentityUser GetUserByName(string name);

    void DeleteUser(IdentityUser user);
    IdentityUser AddDummyUser();
}