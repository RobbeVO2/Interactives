using IA.Domain;

namespace IA.DAL;

public interface IUserInfoRepository
{
    public UserInfo CreateUserInfo(UserInfo userInfo, string userId, int? flowId = null);
}