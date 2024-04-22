using IA.Domain;
using IA.Domain.Question;
using Microsoft.AspNetCore.Identity;

namespace IA.DAL.EF;

public class UserInfoRepository : IUserInfoRepository
{
    private readonly IaDbContext _context;
    public UserInfoRepository(IaDbContext context)
    {
        _context = context;
    }

    public UserInfo CreateUserInfo(UserInfo userInfo, string userName)
    {
        var user = _context.Users.SingleOrDefault(u => u.UserName == userName);
        if (user != null && user.UserName != null)
        {
            user.Email = userInfo.Email;
            user.PhoneNumber = userInfo.PhoneNumber;
            user.UserName = userInfo.Name.Replace(' ', '_');
        }
        _context.UserInfo.Add(userInfo);
        _context.SaveChanges();
        return userInfo;
    }
}