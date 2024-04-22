using System.Dynamic;
using IA.Domain;
using Microsoft.AspNetCore.Identity;

namespace IA.BL;

public interface IUserInfoManager
{
    public UserInfo AddUserInfo(string Name, string Email, string Phonenumber, int flowid, string userName);
}