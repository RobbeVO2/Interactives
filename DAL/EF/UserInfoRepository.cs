using IA.Domain;
using IA.Domain.Question;

namespace IA.DAL.EF;

public class UserInfoRepository : IUserInfoRepository
{
    private readonly IaDbContext _context;
    public UserInfoRepository(IaDbContext context)
    {
        _context = context;
    }

    public UserInfo CreateUserInfo(UserInfo userInfo)
    {
        _context.UserInfo.Add(userInfo);
        //_context.SaveChanges(); zou vervangen moeten zijn door de UnitOfWork
        return userInfo;
    }
}