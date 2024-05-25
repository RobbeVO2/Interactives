using IA.Domain;
using Microsoft.AspNetCore.Identity;

namespace IA.DAL;

public interface IParticipantRepository
{
    Participant GetUserById(Guid id);
    void RemoveUser(Participant user);
    Participant CreateUser(Participant user);
    void RemoveUserAndNullifyReferences(Participant user);
    Participant ReadParticipantByEmail(string email);
}