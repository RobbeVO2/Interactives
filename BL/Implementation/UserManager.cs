using IA.BL;
using IA.DAL;
using IA.Domain;

namespace IA.BL.Implementation;

public class UserManager : IUserManager
{
    private readonly IRepository<User> _userRepository;

    public UserManager(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public IQueryable<User> GetAllUsers()
    {
        return _userRepository.ReadAll();
    }

    public User GetUser(int id)
    {
        return _userRepository.ReadById(id);
    }

    public void AddUser(User user)
    {
        _userRepository.Create(user);
    }

    public void UpdateUser(User user)
    {
        _userRepository.Update(user);
    }

    public void DeleteUser(int id)
    {
        _userRepository.Delete(id);
    }
}