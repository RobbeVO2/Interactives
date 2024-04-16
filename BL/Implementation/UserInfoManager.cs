using IA.DAL;
using IA.Domain;
using IA.Domain.Question;

namespace IA.BL.Implementation;

public class UserInfoManager : IUserInfoManager
{
    private readonly IUserInfoRepository _userInfoRepository;
    private readonly IFlowManager _flowManager;
    public UserInfoManager(IUserInfoRepository userInfoRepository, IFlowManager flowManager)
    {
        _userInfoRepository = userInfoRepository;
        _flowManager = flowManager;
    }
    

    public UserInfo AddUserInfo(string Name, string Email, string Phonenumber, int flowid)
    {
        UserInfo userInfo = new UserInfo
        {
            Name = Name,
            Email = Email,
            PhoneNumber = Phonenumber,
            Flow = _flowManager.GetFlow(flowid) 
        };
        return _userInfoRepository.CreateUserInfo(userInfo);
        
    }
}