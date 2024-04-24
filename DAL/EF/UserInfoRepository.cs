using IA.Domain;

namespace IA.DAL.EF;

public class UserInfoRepository : IUserInfoRepository
{
    private readonly IaDbContext _context;
    public UserInfoRepository(IaDbContext context)
    {
        _context = context;
    }

    public UserInfo CreateUserInfo(UserInfo userInfo, string userId)
    {
        if (Guid.TryParse(userId, out var guid))
        {
            var user = _context.Participants.Find(guid);
            if (user != null) user.UserInfo = userInfo;
            userInfo.Participant = user;
            _context.SaveChanges();
        }
        return userInfo;
    }
}