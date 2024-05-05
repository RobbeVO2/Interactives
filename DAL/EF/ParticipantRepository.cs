using IA.Domain;
using Microsoft.AspNetCore.Identity;

namespace IA.DAL.EF;

public class ParticipantRepository : IParticipantRepository
{
    private readonly IaDbContext _context;

    public ParticipantRepository(IaDbContext context)
    {
        _context = context;
    }

    public Participant GetUserById(Guid id)
    {
        return _context.Participants.Find(id);
    }

    public void RemoveUser(Participant user)
    {
        if (user == null) return;
        _context.Participants.Remove(user);
        _context.SaveChanges();
    }

    public Participant CreateUser(Participant user)
    {
        var dbUser = _context.Participants.Add(user);
        _context.SaveChanges();
        return dbUser.Entity;
    }

    public void RemoveUserAndNullifyReferences(Participant user)
    {
        if (user == null) return;
        // Find all entities referencing the user
        var entitiesToUpdate = _context.Answers.Where(e => e.User == user).ToList();

        foreach (var answer in entitiesToUpdate)
        {
            // Nullify the foreign key reference
            answer.User = null;
        }

        // Delete the user
        _context.Participants.Remove(user);
        _context.SaveChanges();
    }
}