using IA.Domain;

namespace IA.DAL;

public interface IParticipantRepository
{
    Participant GetUserById(Guid id);
    Participant CreateUser(Participant user);
}