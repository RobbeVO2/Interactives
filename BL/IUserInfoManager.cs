using System.Dynamic;
using IA.Domain;

namespace IA.BL;

public interface IUserInfoManager
{
    public UserInfo AddUserInfo(string name, string email, string phoneNumber, string userId, int? flowId);
}