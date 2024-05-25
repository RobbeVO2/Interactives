using IA.DAL;
using IA.Domain;
using Microsoft.AspNetCore.Identity;

namespace IA.BL.Implementation;

public class ParticipantManager : IParticipantManager
{
    private readonly IParticipantRepository _participantRepository;

    public ParticipantManager(IParticipantRepository participantRepository)
    {
        _participantRepository = participantRepository;
    }

    public Participant GetUserById(string id)
    {
        if (Guid.TryParse(id, out var guid))
        {
            return _participantRepository.GetUserById(guid);
        }
        return null;
    }

    public void DeleteUser(Participant user)
    {
        _participantRepository.RemoveUserAndNullifyReferences(user);
    }

    public Participant AddParticipant(Participant newParticipant)
    {
        return _participantRepository.CreateUser(newParticipant);
    }

    public Participant AddDummyUser(int? flowId = null)
    {
       
        var dummyUser = new Participant {FlowId = flowId};
        return _participantRepository.CreateUser(dummyUser);
    }

    public Participant GetParticipantByEmail(string email)
    {
        return _participantRepository.ReadParticipantByEmail(email);
    }
}