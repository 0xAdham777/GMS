using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.RolePermission;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.RolePermission
{
    public static class RolePermissionData
    {
        public static async Task<RolePermissionDTO?> GetRolePermissionById(int rolePermissionId)
        {
            using var context = new GymDbContext();

            var rolePermission = await context.RolePermissions
                .Where(rp => rp.RolePermissionID == rolePermissionId)
                .Select(rp => new RolePermissionDTO(rp.RolePermissionID, rp.RoleID, rp.PermissionID, rp.AssignedDate))
                .FirstOrDefaultAsync();

            return rolePermission;
        }

        public static async Task<List<RolePermissionDTO>> GetAllRolePermissions()
        {
            using var context = new GymDbContext();

            return await context.RolePermissions
                .Select(rp => new RolePermissionDTO(rp.RolePermissionID, rp.RoleID, rp.PermissionID, rp.AssignedDate))
                .ToListAsync();
        }

        public static async Task<int> AddNewRolePermission(RolePermissionDTO dto)
        {
            using var context = new GymDbContext();

            var rolePermission = new Database.RolePermission
            {
                RoleID = dto.RoleID,
                PermissionID = dto.PermissionID,
                AssignedDate = dto.AssignedDate ?? DateTime.Now
            };

            await context.RolePermissions.AddAsync(rolePermission);

            await context.SaveChangesAsync();

            return rolePermission.RolePermissionID;
        }

        public static async Task<bool> UpdateRolePermission(RolePermissionDTO dto)
        {
            using var context = new GymDbContext();

            var rolePermission = await context.RolePermissions.FindAsync(dto.RolePermissionID);

            if (rolePermission == null)
                return false;

            rolePermission.RoleID = dto.RoleID;
            rolePermission.PermissionID = dto.PermissionID;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteRolePermission(int rolePermissionId)
        {
            using var context = new GymDbContext();

            var rolePermission = await context.RolePermissions.FirstOrDefaultAsync(rp => rp.RolePermissionID == rolePermissionId);

            if (rolePermission == null)
                return false;

            context.RolePermissions.Remove(rolePermission);

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int rolePermissionId)
        {
            using var context = new GymDbContext();
            return await context.RolePermissions.AnyAsync(rp => rp.RolePermissionID == rolePermissionId);
        }

        public static async Task<bool> ExistsByRoleAndPermission(int roleId, int permissionId)
        {
            using var context = new GymDbContext();
            return await context.RolePermissions.AnyAsync(rp => rp.RoleID == roleId && rp.PermissionID == permissionId);
        }

        public static async Task<bool> ExistsByRoleAndPermissionExcept(int roleId, int permissionId, int rolePermissionId)
        {
            using var context = new GymDbContext();
            return await context.RolePermissions.AnyAsync(rp => rp.RoleID == roleId && rp.PermissionID == permissionId && rp.RolePermissionID != rolePermissionId);
        }

        public static async Task<bool> IsValidRole(int roleId)
        {
            using var context = new GymDbContext();
            return await context.Roles.AnyAsync(r => r.RoleID == roleId);
        }

        public static async Task<bool> IsValidPermission(int permissionId)
        {
            using var context = new GymDbContext();
            return await context.Permissions.AnyAsync(p => p.PermissionID == permissionId);
        }

        public static async Task<(List<RolePermissionDTO> Items, int TotalCount)> GetRolePermissionsPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.RolePermissions.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.RolePermissionID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new RolePermissionDTO(e.RolePermissionID, e.RoleID, e.PermissionID, e.AssignedDate))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
