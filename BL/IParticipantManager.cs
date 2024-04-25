using IA.Domain;
using Microsoft.AspNetCore.Identity;

namespace IA.BL;

public interface IParticipantManager
{
    Participant GetUserById(string id);
    
    void DeleteUser(Participant user);
    Participant AddDummyUser(int? flowId = null);
}