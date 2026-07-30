using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.UserRole;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.UserRole
{
    public static class UserRoleData
    {
        public static async Task<UserRoleDTO?> GetUserRoleById(int userRoleId)
        {
            using var context = new GymDbContext();

            return await context.UserRoles
                .Where(ur => ur.UserRoleID == userRoleId)
                .Select(ur => new UserRoleDTO(ur.UserRoleID, ur.UserID, ur.RoleID, ur.AssignedDate))
                .FirstOrDefaultAsync();
        }

        public static async Task<List<UserRoleDTO>> GetAllUserRoles()
        {
            using var context = new GymDbContext();

            return await context.UserRoles
                .Select(ur => new UserRoleDTO(ur.UserRoleID, ur.UserID, ur.RoleID, ur.AssignedDate))
                .ToListAsync();
        }

        public static async Task<int> AddNewUserRole(UserRoleDTO dto)
        {
            using var context = new GymDbContext();

            var userRole = new Database.UserRole
            {
                UserID = dto.UserID,
                RoleID = dto.RoleID,
                AssignedDate = dto.AssignedDate ?? DateTime.Now
            };

            await context.UserRoles.AddAsync(userRole);
            await context.SaveChangesAsync();

            return userRole.UserRoleID;
        }

        public static async Task<bool> UpdateUserRole(UserRoleDTO dto)
        {
            using var context = new GymDbContext();

            var userRole = await context.UserRoles.FindAsync(dto.UserRoleID);

            if (userRole == null)
                return false;

            userRole.UserID = dto.UserID;
            userRole.RoleID = dto.RoleID;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteUserRole(int userRoleId)
        {
            using var context = new GymDbContext();

            var userRole = await context.UserRoles.FirstOrDefaultAsync(ur => ur.UserRoleID == userRoleId);

            if (userRole == null)
                return false;

            context.UserRoles.Remove(userRole);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int userRoleId)
        {
            using var context = new GymDbContext();
            return await context.UserRoles.AnyAsync(ur => ur.UserRoleID == userRoleId);
        }

        public static async Task<bool> ExistsByUserAndRole(int userId, int roleId)
        {
            using var context = new GymDbContext();
            return await context.UserRoles.AnyAsync(ur => ur.UserID == userId && ur.RoleID == roleId);
        }

        public static async Task<bool> ExistsByUserAndRoleExcept(int userId, int roleId, int userRoleId)
        {
            using var context = new GymDbContext();
            return await context.UserRoles.AnyAsync(ur => ur.UserID == userId && ur.RoleID == roleId && ur.UserRoleID != userRoleId);
        }

        public static async Task<bool> IsValidUser(int userId)
        {
            using var context = new GymDbContext();
            return await context.Users.AnyAsync(u => u.UserID == userId);
        }

        public static async Task<bool> IsValidRole(int roleId)
        {
            using var context = new GymDbContext();
            return await context.Roles.AnyAsync(r => r.RoleID == roleId);
        }

        public static async Task<(List<UserRoleDTO> Items, int TotalCount)> GetUserRolesPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.UserRoles.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.UserRoleID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new UserRoleDTO(e.UserRoleID, e.UserID, e.RoleID, e.AssignedDate))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
