using System.Dynamic;
using IA.Domain;

namespace IA.BL;

public interface IUserInfoManager
{
    public UserInfo AddUserInfo(string Name, string Email, string Phonenumber, int flowid);
}