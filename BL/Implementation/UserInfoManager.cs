using System.ComponentModel.DataAnnotations;
using System.Text;
using IA.DAL;
using IA.Domain;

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
    

    public UserInfo AddUserInfo(string name, string email, string phoneNumber, int flowId, string userName)
    {
        var userInfo = new UserInfo
        {
            Name = name,
            Email = email,
            PhoneNumber = phoneNumber,
            Flow = _flowManager.GetFlow(flowId) 
        };
        var errors = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(userInfo, new ValidationContext(userInfo), errors,
            validateAllProperties: true);
        if (!isValid)
        {
            var sb = new StringBuilder();
            foreach (var err in errors)
            {
                sb.Append("|" + err.ErrorMessage);
            }
            throw new ValidationException(sb.ToString());
        }

        return _userInfoRepository.CreateUserInfo(userInfo, userName);
        
    }
}