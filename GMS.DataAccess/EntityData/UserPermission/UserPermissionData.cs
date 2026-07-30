using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.UserPermission;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.UserPermission
{
    public static class UserPermissionData
    {
        public static async Task<UserPermissionDTO?> GetUserPermissionById(int userPermissionId)
        {
            using var context = new GymDbContext();

            return await context.UserPermissions
                .Where(up => up.UserPermissionID == userPermissionId)
                .Select(up => new UserPermissionDTO(up.UserPermissionID, up.UserID, up.PermissionID, up.AssignedDate))
                .FirstOrDefaultAsync();
        }

        public static async Task<List<UserPermissionDTO>> GetAllUserPermissions()
        {
            using var context = new GymDbContext();

            return await context.UserPermissions
                .Select(up => new UserPermissionDTO(up.UserPermissionID, up.UserID, up.PermissionID, up.AssignedDate))
                .ToListAsync();
        }

        public static async Task<int> AddNewUserPermission(UserPermissionDTO dto)
        {
            using var context = new GymDbContext();

            var userPermission = new Database.UserPermission
            {
                UserID = dto.UserID,
                PermissionID = dto.PermissionID,
                AssignedDate = dto.AssignedDate ?? DateTime.Now
            };

            await context.UserPermissions.AddAsync(userPermission);
            await context.SaveChangesAsync();

            return userPermission.UserPermissionID;
        }

        public static async Task<bool> UpdateUserPermission(UserPermissionDTO dto)
        {
            using var context = new GymDbContext();

            var userPermission = await context.UserPermissions.FindAsync(dto.UserPermissionID);

            if (userPermission == null)
                return false;

            userPermission.UserID = dto.UserID;
            userPermission.PermissionID = dto.PermissionID;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteUserPermission(int userPermissionId)
        {
            using var context = new GymDbContext();

            var userPermission = await context.UserPermissions.FirstOrDefaultAsync(up => up.UserPermissionID == userPermissionId);

            if (userPermission == null)
                return false;

            context.UserPermissions.Remove(userPermission);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int userPermissionId)
        {
            using var context = new GymDbContext();
            return await context.UserPermissions.AnyAsync(up => up.UserPermissionID == userPermissionId);
        }

        public static async Task<bool> ExistsByUserAndPermission(int userId, int permissionId)
        {
            using var context = new GymDbContext();
            return await context.UserPermissions.AnyAsync(up => up.UserID == userId && up.PermissionID == permissionId);
        }

        public static async Task<bool> ExistsByUserAndPermissionExcept(int userId, int permissionId, int userPermissionId)
        {
            using var context = new GymDbContext();
            return await context.UserPermissions.AnyAsync(up => up.UserID == userId && up.PermissionID == permissionId && up.UserPermissionID != userPermissionId);
        }

        public static async Task<bool> IsValidUser(int userId)
        {
            using var context = new GymDbContext();
            return await context.Users.AnyAsync(u => u.UserID == userId);
        }

        public static async Task<bool> IsValidPermission(int permissionId)
        {
            using var context = new GymDbContext();
            return await context.Permissions.AnyAsync(p => p.PermissionID == permissionId);
        }

        public static async Task<(List<UserPermissionDTO> Items, int TotalCount)> GetUserPermissionsPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.UserPermissions.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.UserPermissionID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new UserPermissionDTO(e.UserPermissionID, e.UserID, e.PermissionID, e.AssignedDate))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
