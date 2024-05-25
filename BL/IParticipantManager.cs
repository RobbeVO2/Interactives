using System.Collections;
using IA.Domain;
using Microsoft.AspNetCore.Identity;

namespace IA.BL;

public interface IParticipantManager
{
    Participant GetUserById(string id);
    
    void DeleteUser(Participant user);
    Participant AddParticipant(Participant newParticipant);
    Participant AddDummyUser(int? flowId = null);
    Participant GetParticipantByEmail(string email);
}