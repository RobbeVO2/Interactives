using IA.DAL;
using IA.Domain;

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
        if (Guid.TryParse(id, out var guid)) return _participantRepository.GetUserById(guid);
        return null;
    }


    public Participant AddDummyUser(int? flowId = null)
    {
        var dummyUser = new Participant { FlowId = flowId };
        return _participantRepository.CreateUser(dummyUser);
    }
}