using System.ComponentModel.DataAnnotations;
using System.Text;
using IA.DAL;
using IA.Domain;
using IA.Domain.Question;
using Microsoft.AspNetCore.Identity;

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
    

    public UserInfo AddUserInfo(string Name, string Email, string Phonenumber, int flowid, string userName)
    {
        UserInfo userInfo = new UserInfo
        {
            Name = Name,
            Email = Email,
            PhoneNumber = Phonenumber,
            Flow = _flowManager.GetFlow(flowid) 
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