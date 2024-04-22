using IA.DAL;
using Microsoft.AspNetCore.Identity;

namespace IA.BL.Implementation;

public class UserManager : IUserManager
{
    private readonly IUserRepository _userRepository;

    public UserManager(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public IdentityUser GetUserById(string id)
    {
        return _userRepository.GetUserById(id);
    }

    public IdentityUser GetUserByName(string name)
    {
        return _userRepository.GetUserByName(name);
    }

    public void DeleteUser(IdentityUser user)
    {
        _userRepository.RemoveUserAndNullifyReferences(user);
    }

    public IdentityUser AddDummyUser()
    {
        var dummyUser = new IdentityUser("dummy1.phygital@interactives.be");
        return _userRepository.CreateUser(dummyUser);
    }
}