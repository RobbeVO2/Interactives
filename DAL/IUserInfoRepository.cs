using IA.Domain;
using Microsoft.AspNetCore.Identity;

namespace IA.DAL;

public interface IUserInfoRepository
{
    public UserInfo CreateUserInfo(UserInfo userInfo, string userId, int? flowId = null);
}