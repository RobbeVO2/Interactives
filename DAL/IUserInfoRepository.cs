namespace IA.Domain.Question;

public interface IUserInfoRepository
{
    public UserInfo CreateUserInfo(UserInfo userInfo, string userId, int? flowId = null);
}