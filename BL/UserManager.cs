using IA.BL;
using IA.DAL;
using IA.Domain;

namespace IA.BL;

public class UserManager : IManager<User>
{
    private readonly IRepository<User> _userRepository;

    public UserManager(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public IEnumerable<User> GetAll()
    {
        return _userRepository.ReadAll();
    }

    public User GetById(int id)
    {
        return _userRepository.ReadById(id);
    }

    public User Create(User user)
    {
        return _userRepository.Create(user);
    }

    public void Update(User user)
    {
        _userRepository.Update(user);
    }

    public void Delete(int id)
    {
        _userRepository.Delete(id);
    }

    public Task<User> GetNextQuestion()
    {
        throw new NotImplementedException();
    }

    public void ProcessAnswer(int questionId, int answerId)
    {
        throw new NotImplementedException();
    }
}