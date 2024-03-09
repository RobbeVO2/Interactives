using IA.Domain;

namespace IA.BL;

public interface IUserManager
{
    
    User GetUser(int id);
    
    IQueryable<User> GetAllUsers();
    
    void AddUser(User user);
    
    void UpdateUser(User user);
    
    void DeleteUser(int id);
    
}