using Microsoft.AspNetCore.Identity;

namespace IA.BL;

public interface IRoleManager
{
    public Task CreateRolesAsync();
    public Task CreateRoleAsync(string roleName);
}