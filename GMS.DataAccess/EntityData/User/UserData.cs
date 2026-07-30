using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.User;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.User
{
    public static class UserData
    {
        public static async Task<UserDTO?> GetUserById(int userId)
        {
            using var context = new GymDbContext();

            return await context.Users
                .Where(u => u.UserID == userId)
                .Select(u => new UserDTO(u.UserID, u.EmployeeID, u.Username, u.PasswordHash, u.IsActive))
                .FirstOrDefaultAsync();
        }

        public static async Task<List<UserDTO>> GetAllUsers()
        {
            using var context = new GymDbContext();

            return await context.Users
                .Select(u => new UserDTO(u.UserID, u.EmployeeID, u.Username, u.PasswordHash, u.IsActive))
                .ToListAsync();
        }

        public static async Task<int> AddNewUser(UserDTO dto)
        {
            using var context = new GymDbContext();

            var user = new Database.User
            {
                EmployeeID = dto.EmployeeID,
                Username = dto.Username,
                PasswordHash = dto.PasswordHash,
                IsActive = dto.IsActive
            };

            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            return user.UserID;
        }

        public static async Task<bool> UpdateUser(UserDTO dto)
        {
            using var context = new GymDbContext();

            var user = await context.Users.FindAsync(dto.UserID);

            if (user == null)
                return false;

            user.EmployeeID = dto.EmployeeID;
            user.Username = dto.Username;
            user.PasswordHash = dto.PasswordHash;
            user.IsActive = dto.IsActive;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteUser(int userId)
        {
            using var context = new GymDbContext();

            var user = await context.Users.FirstOrDefaultAsync(u => u.UserID == userId);

            if (user == null)
                return false;

            context.Users.Remove(user);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int userId)
        {
            using var context = new GymDbContext();
            return await context.Users.AnyAsync(u => u.UserID == userId);
        }

        public static async Task<bool> ExistsByEmployeeId(int employeeId)
        {
            using var context = new GymDbContext();
            return await context.Users.AnyAsync(u => u.EmployeeID == employeeId);
        }

        public static async Task<bool> ExistsByUsername(string username)
        {
            using var context = new GymDbContext();
            return await context.Users.AnyAsync(u => u.Username == username);
        }

        public static async Task<bool> ExistsByUsernameExcept(string username, int userId)
        {
            using var context = new GymDbContext();
            return await context.Users.AnyAsync(u => u.Username == username && u.UserID != userId);
        }

        public static async Task<bool> IsValidEmployee(int employeeId)
        {
            using var context = new GymDbContext();
            return await context.Employees.AnyAsync(e => e.EmployeeID == employeeId);
        }

        public static async Task<bool> IsReferencedByAuditLogs(int userId)
        {
            using var context = new GymDbContext();
            return await context.AuditLogs.AnyAsync(a => a.UserID == userId);
        }

        public static async Task<bool> IsReferencedByInvoices(int userId)
        {
            using var context = new GymDbContext();
            return await context.Invoices.AnyAsync(i => i.CreatedByUserID == userId);
        }

        public static async Task<bool> IsReferencedByEmployeeSalaries(int userId)
        {
            using var context = new GymDbContext();
            return await context.EmployeeSalaries.AnyAsync(s => s.CreatedByUserID == userId);
        }

        public static async Task<bool> IsReferencedByInventoryTransactions(int userId)
        {
            using var context = new GymDbContext();
            return await context.InventoryTransactions.AnyAsync(t => t.CreatedByUserID == userId);
        }

        public static async Task<UserDTO?> GetByUsername(string username)
        {
            using var context = new GymDbContext();

            return await context.Users
                .Where(u => u.Username == username)
                .Select(u => new UserDTO(u.UserID, u.EmployeeID, u.Username, u.PasswordHash, u.IsActive))
                .FirstOrDefaultAsync();
        }

        public static async Task<(List<UserDTO> Items, int TotalCount)> GetUsersPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.Users.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.UserID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new UserDTO(e.UserID, e.EmployeeID, e.Username, e.PasswordHash, e.IsActive))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
