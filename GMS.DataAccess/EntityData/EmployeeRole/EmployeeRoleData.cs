using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.EmployeeRole;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.EmployeeRole
{
    public static class EmployeeRoleData
    {
        public static async Task<EmployeeRoleDTO?> GetEmployeeRoleById(int employeeRoleId)
        {
            using var context = new GymDbContext();

            return await context.EmployeeRoles
                .Where(r => r.EmployeeRoleID == employeeRoleId)
                .Select(r => new EmployeeRoleDTO(r.EmployeeRoleID, r.RoleName, r.Description))
                .FirstOrDefaultAsync();
        }

        public static async Task<List<EmployeeRoleDTO>> GetAllEmployeeRoles()
        {
            using var context = new GymDbContext();

            return await context.EmployeeRoles
                .Select(r => new EmployeeRoleDTO(r.EmployeeRoleID, r.RoleName, r.Description))
                .ToListAsync();
        }

        public static async Task<int> AddNewEmployeeRole(EmployeeRoleDTO dto)
        {
            using var context = new GymDbContext();

            var role = new Database.EmployeeRole
            {
                RoleName = dto.RoleName,
                Description = dto.Description
            };

            await context.EmployeeRoles.AddAsync(role);
            await context.SaveChangesAsync();

            return role.EmployeeRoleID;
        }

        public static async Task<bool> UpdateEmployeeRole(EmployeeRoleDTO dto)
        {
            using var context = new GymDbContext();

            var role = await context.EmployeeRoles.FindAsync(dto.EmployeeRoleID);

            if (role == null)
                return false;

            role.RoleName = dto.RoleName;
            role.Description = dto.Description;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteEmployeeRole(int employeeRoleId)
        {
            using var context = new GymDbContext();

            var role = await context.EmployeeRoles.FindAsync(employeeRoleId);

            if (role == null)
                return false;

            context.EmployeeRoles.Remove(role);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int employeeRoleId)
        {
            using var context = new GymDbContext();
            return await context.EmployeeRoles.AnyAsync(r => r.EmployeeRoleID == employeeRoleId);
        }

        public static async Task<bool> ExistsByName(string roleName)
        {
            using var context = new GymDbContext();
            return await context.EmployeeRoles.AnyAsync(r => r.RoleName == roleName);
        }

        public static async Task<bool> ExistsByNameExcept(string roleName, int employeeRoleId)
        {
            using var context = new GymDbContext();
            return await context.EmployeeRoles.AnyAsync(r => r.RoleName == roleName && r.EmployeeRoleID != employeeRoleId);
        }

        public static async Task<bool> IsReferencedByEmployees(int employeeRoleId)
        {
            using var context = new GymDbContext();
            return await context.Employees.AnyAsync(e => e.EmployeeRoleID == employeeRoleId);
        }

        public static async Task<(List<EmployeeRoleDTO> Items, int TotalCount)> GetEmployeeRolesPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.EmployeeRoles.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.EmployeeRoleID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EmployeeRoleDTO(e.EmployeeRoleID, e.RoleName, e.Description))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
