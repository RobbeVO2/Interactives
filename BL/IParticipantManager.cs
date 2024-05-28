using IA.Domain;

namespace IA.BL;

public interface IParticipantManager
{
    Participant GetUserById(string id);

    
    
    Participant AddDummyUser(int? flowId = null);
   
}