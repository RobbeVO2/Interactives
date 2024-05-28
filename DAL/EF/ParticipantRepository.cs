using IA.Domain;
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


    public Participant CreateUser(Participant user)
    {
        var dbUser = _context.Participants.Add(user);
        return dbUser.Entity;
    }
}