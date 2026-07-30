using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Permission;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.Permission
{
    public static class PermissionData
    {
        public static async Task<PermissionDTO?> GetPermissionById(int permissionId)
        {
            using var context = new GymDbContext();

            var permission = await context.Permissions
                .Where(p => p.PermissionID == permissionId)
                .Select(p => new PermissionDTO(p.PermissionID, p.PermissionName, p.Description))
                .FirstOrDefaultAsync();

            return permission;
        }

        public static async Task<List<PermissionDTO>> GetAllPermissions()
        {
            using var context = new GymDbContext();

            return await context.Permissions
                .Select(p => new PermissionDTO(p.PermissionID, p.PermissionName, p.Description))
                .ToListAsync();
        }

        public static async Task<int> AddNewPermission(PermissionDTO dto)
        {
            using var context = new GymDbContext();

            var permission = new Database.Permission
            {
                PermissionName = dto.PermissionName,
                Description = dto.Description
            };

            await context.Permissions.AddAsync(permission);

            await context.SaveChangesAsync();

            return permission.PermissionID;
        }

        public static async Task<bool> UpdatePermission(PermissionDTO dto)
        {
            using var context = new GymDbContext();

            var permission = await context.Permissions.FindAsync(dto.PermissionID);

            if (permission == null)
                return false;

            permission.PermissionName = dto.PermissionName;
            permission.Description = dto.Description;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeletePermission(int permissionId)
        {
            using var context = new GymDbContext();

            var permission = await context.Permissions.FirstOrDefaultAsync(p => p.PermissionID == permissionId);

            if (permission == null)
                return false;

            context.Permissions.Remove(permission);

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int permissionId)
        {
            using var context = new GymDbContext();
            return await context.Permissions.AnyAsync(p => p.PermissionID == permissionId);
        }

        public static async Task<bool> ExistsByName(string permissionName)
        {
            using var context = new GymDbContext();
            return await context.Permissions.AnyAsync(p => p.PermissionName == permissionName);
        }

        public static async Task<bool> ExistsByNameExcept(string permissionName, int permissionId)
        {
            using var context = new GymDbContext();
            return await context.Permissions.AnyAsync(p => p.PermissionName == permissionName && p.PermissionID != permissionId);
        }

        public static async Task<bool> IsReferencedByRolePermissions(int permissionId)
        {
            using var context = new GymDbContext();
            return await context.RolePermissions.AnyAsync(rp => rp.PermissionID == permissionId);
        }

        public static async Task<bool> IsReferencedByUserPermissions(int permissionId)
        {
            using var context = new GymDbContext();
            return await context.UserPermissions.AnyAsync(up => up.PermissionID == permissionId);
        }

        public static async Task<(List<PermissionDTO> Items, int TotalCount)> GetPermissionsPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.Permissions.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.PermissionID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new PermissionDTO(e.PermissionID, e.PermissionName, e.Description))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
