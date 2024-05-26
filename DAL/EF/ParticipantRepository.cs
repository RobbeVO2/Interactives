using IA.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
    }

    public Participant CreateUser(Participant user)
    {
        var dbUser = _context.Participants.Add(user);
        return dbUser.Entity;
    }

    public void RemoveUserAndNullifyReferences(Participant user)
    {
        if (user == null) return;
        var entitiesToUpdate = _context.Answers.Where(e => e.User == user).ToList();

        foreach (var answer in entitiesToUpdate)
        {
            answer.User = null;
        }

        _context.Participants.Remove(user);
    }

    public Participant ReadParticipantByEmail(string email)
    {
        return _context.Participants
            .Include(p => p.UserInfo)
            .FirstOrDefault(p => p.UserInfo.Email == email);
    }
}