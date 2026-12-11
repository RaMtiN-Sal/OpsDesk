using Microsoft.AspNetCore.Identity;
using OpsDesk.Models;
using Microsoft.EntityFrameworkCore;

namespace OpsDesk.Services
{

    public record UserRow(string Id, string Email, string? Role);
    public class UserAdminService(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        private static readonly string[] AllowedRoles = [Roles.Employee, Roles.Technician, Roles.Admin];
        public async Task<List<UserRow>> ListUsersAsync()
        {
            return await db.Users
                .AsNoTracking()
                .OrderBy(u => u.Email)
                .Select(u => new UserRow(
                    u.Id,
                    u.Email!,
                    (from ur in db.UserRoles
                     join r in db.Roles on ur.RoleId equals r.Id
                     where ur.UserId == u.Id
                     select r.Name).FirstOrDefault()))
                .ToListAsync();
        }

        public async Task<SetRoleResult> SetRoleAsync(string userId, string newRole, string actingAdminId)
        {
            if (!AllowedRoles.Contains(newRole))
            {
                return SetRoleResult.InvalidRole;
            }

            if(userId == actingAdminId)
            {
                return SetRoleResult.CannotChangeOwnRole;
            }

            var user = await userManager.FindByIdAsync(userId);
            if(user is null)
            {
                return SetRoleResult.UserNotFound;
            }
            var currentRoles = await userManager.GetRolesAsync(user);

            if (currentRoles.Count == 1 && currentRoles[0] == newRole)
            {
                return SetRoleResult.Success;
            }

            if (currentRoles.Contains(Roles.Admin) && newRole != Roles.Admin)
            {
                var admins = await userManager.GetUsersInRoleAsync(Roles.Admin);
                if(admins.Count <= 1)
                {
                    return SetRoleResult.CannotRemoveLastAdmin;
                }
            }


            var removeResult = await userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to remove roles from user {userId}: {string.Join(", ", removeResult.Errors.Select(e => e.Description))}");
            }

            var addResult = await userManager.AddToRoleAsync(user, newRole);
            if (!addResult.Succeeded)
            {
                throw new InvalidOperationException($"Failed to add role {newRole} to user {userId}: {string.Join(", ", addResult.Errors.Select(e => e.Description))}");
            }

            await userManager.UpdateSecurityStampAsync(user);
            return SetRoleResult.Success;

        }


    }
}
