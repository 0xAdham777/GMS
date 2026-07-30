using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Role;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.Role
{
    public static class RoleData
    {
        public static async Task<RoleDTO?> GetRoleById(int roleId)
        {
            using var context = new GymDbContext();

            var role = await context.Roles
                .Where(r => r.RoleID == roleId)
                .Select(r => new RoleDTO(r.RoleID, r.RoleName, r.Description))
                .FirstOrDefaultAsync();

            return role;
        }

        public static async Task<List<RoleDTO>> GetAllRoles()
        {
            using var context = new GymDbContext();

            return await context.Roles
                .Select(r => new RoleDTO(r.RoleID, r.RoleName, r.Description))
                .ToListAsync();
        }

        public static async Task<int> AddNewRole(RoleDTO dto)
        {
            using var context = new GymDbContext();

            var role = new Database.Role
            {
                RoleName = dto.RoleName,
                Description = dto.Description
            };

            await context.Roles.AddAsync(role);

            await context.SaveChangesAsync();

            return role.RoleID;
        }

        public static async Task<bool> UpdateRole(RoleDTO dto)
        {
            using var context = new GymDbContext();

            var role = await context.Roles.FindAsync(dto.RoleID);

            if (role == null)
                return false;

            role.RoleName = dto.RoleName;
            role.Description = dto.Description;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteRole(int roleId)
        {
            using var context = new GymDbContext();

            var role = await context.Roles.FirstOrDefaultAsync(r => r.RoleID == roleId);

            if (role == null)
                return false;

            context.Roles.Remove(role);

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int roleId)
        {
            using var context = new GymDbContext();
            return await context.Roles.AnyAsync(r => r.RoleID == roleId);
        }

        public static async Task<bool> ExistsByName(string roleName)
        {
            using var context = new GymDbContext();
            return await context.Roles.AnyAsync(r => r.RoleName == roleName);
        }

        public static async Task<bool> ExistsByNameExcept(string roleName, int roleId)
        {
            using var context = new GymDbContext();
            return await context.Roles.AnyAsync(r => r.RoleName == roleName && r.RoleID != roleId);
        }

        public static async Task<bool> IsReferencedByUserRoles(int roleId)
        {
            using var context = new GymDbContext();
            return await context.UserRoles.AnyAsync(ur => ur.RoleID == roleId);
        }

        public static async Task<(List<RoleDTO> Items, int TotalCount)> GetRolesPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.Roles.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.RoleID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new RoleDTO(e.RoleID, e.RoleName, e.Description))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
