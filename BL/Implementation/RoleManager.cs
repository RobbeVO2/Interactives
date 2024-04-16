using Microsoft.AspNetCore.Identity;

namespace IA.BL.Implementation;

public class RoleManager : IRoleManager
{
    private readonly RoleManager<IdentityRole> _roleManager;

    public RoleManager(RoleManager<IdentityRole> roleManager)
    {
        _roleManager = roleManager;
    }

    public async Task CreateRolesAsync()
    {
        await CreateRoleAsync("Eindgebruiker");
        await CreateRoleAsync("Beheerder");
        await CreateRoleAsync("Begeleider");
    }

    public async Task CreateRoleAsync(string roleName)
    {
        if (!await _roleManager.RoleExistsAsync(roleName))
        {
            var role = new IdentityRole
            {
                Name = roleName
            };
            await _roleManager.CreateAsync(role);
        }
    }
}