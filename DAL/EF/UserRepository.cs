using Microsoft.AspNetCore.Identity;

namespace IA.DAL.EF;

public class UserRepository : IUserRepository
{
    private readonly IaDbContext _context;

    public UserRepository(IaDbContext context)
    {
        _context = context;
    }

    public IdentityUser GetUserById(string id)
    {
        return _context.Users.Find(id);
    }

    public IdentityUser GetUserByName(string name)
    {
        return _context.Users.SingleOrDefault(u => u.UserName == name);
    }

    public void RemoveUser(IdentityUser user)
    {
        if (user != null && user.UserName != null)
        {
            _context.Users.Remove(user);
            _context.SaveChanges();
        }
    }

    public IdentityUser CreateUser(IdentityUser user)
    {
        var dbUser = _context.Users.Add(user);
        _context.SaveChanges();
        return dbUser.Entity;
    }

    public void RemoveUserAndNullifyReferences(IdentityUser user)
    {
        if (user != null)
        {
            // Find all entities referencing the user
            var entitiesToUpdate = _context.Answers.Where(e => e.User == user).ToList();

            foreach (var answer in entitiesToUpdate)
            {
                // Nullify the foreign key reference
                answer.User = null;
            }

            // Delete the user
            _context.Users.Remove(user);
            _context.SaveChanges();
        }
    }
}