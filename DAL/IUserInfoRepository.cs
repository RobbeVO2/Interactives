using IA.Domain;

namespace IA.DAL;

public interface IUserInfoRepository
{
    public UserInfo CreateUserInfo(UserInfo userInfo);
}