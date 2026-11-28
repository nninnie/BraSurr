using BraSurr.Models;
using Microsoft.AspNetCore.Identity;

namespace BraSurr.Utils;

public static class StaffRoles
{
    // Ger en lista med användar-id och rollnamn för alla admins och moderatorer.
    // Används för att visa en etikett bredvid namnet på deras inlägg.
    public static async Task<Dictionary<string, string>> GetStaffRolesAsync(this UserManager<AppUser> userManager)
    {
        var roles = new Dictionary<string, string>();

        foreach (var user in await userManager.GetUsersInRoleAsync(Roles.Moderator))
        {
            roles[user.Id] = "Moderator";
        }

        foreach (var user in await userManager.GetUsersInRoleAsync(Roles.Admin))
        {
            roles[user.Id] = "Admin";
        }

        return roles;
    }
}
