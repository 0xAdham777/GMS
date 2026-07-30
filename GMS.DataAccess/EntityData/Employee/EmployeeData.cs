using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Employee;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.Employee
{
    public static class EmployeeData
    {
        public static async Task<EmployeeDTO?> GetEmployeeById(int employeeId)
        {
            using var context = new GymDbContext();

            var employee = await context.Employees
                .Where(e => e.EmployeeID == employeeId)
                .Select(e => new EmployeeDTO(
                    e.EmployeeID,
                    e.PersonID,
                    e.EmployeeRoleID,
                    e.HireDate,
                    e.IsActive
                ))
                .FirstOrDefaultAsync();

            return employee;
        }

        public static async Task<List<EmployeeDTO>> GetAllEmployees()
        {
            using var context = new GymDbContext();

            return await context.Employees
                .Select(e => new EmployeeDTO(
                    e.EmployeeID,
                    e.PersonID,
                    e.EmployeeRoleID,
                    e.HireDate,
                    e.IsActive
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewEmployee(EmployeeDTO dto)
        {
            using var context = new GymDbContext();

            var employee = new Database.Employee
            {
                PersonID = dto.PersonID,
                EmployeeRoleID = dto.EmployeeRoleID,
                HireDate = dto.HireDate,
                IsActive = dto.IsActive
            };

            await context.Employees.AddAsync(employee);
            await context.SaveChangesAsync();

            return employee.EmployeeID;
        }

        public static async Task<bool> UpdateEmployee(EmployeeDTO dto)
        {
            using var context = new GymDbContext();

            var employee = await context.Employees.FindAsync(dto.EmployeeID);

            if (employee == null)
                return false;

            employee.PersonID = dto.PersonID;
            employee.EmployeeRoleID = dto.EmployeeRoleID;
            employee.HireDate = dto.HireDate;
            employee.IsActive = dto.IsActive;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteEmployee(int employeeId)
        {
            using var context = new GymDbContext();

            var employee = await context.Employees.FirstOrDefaultAsync(e => e.EmployeeID == employeeId);

            if (employee == null)
                return false;

            context.Employees.Remove(employee);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int employeeId)
        {
            using var context = new GymDbContext();
            return await context.Employees.AnyAsync(e => e.EmployeeID == employeeId);
        }

        public static async Task<bool> ExistsByPersonId(int personId)
        {
            using var context = new GymDbContext();
            return await context.Employees.AnyAsync(e => e.PersonID == personId);
        }

        public static async Task<bool> ExistsByPersonIdExcept(int personId, int employeeId)
        {
            using var context = new GymDbContext();
            return await context.Employees.AnyAsync(e => e.PersonID == personId && e.EmployeeID != employeeId);
        }

        public static async Task<bool> ExistsByEmployeeRoleId(int employeeRoleID)
        {
            using var context = new GymDbContext();
            return await context.Employees.AnyAsync(e => e.EmployeeRoleID == employeeRoleID);
        }

        public static async Task<bool> IsValidPerson(int personId)
        {
            using var context = new GymDbContext();
            return await context.Persons.AnyAsync(p => p.PersonID == personId);
        }

        public static async Task<bool> IsValidEmployeeRole(int employeeRoleId)
        {
            using var context = new GymDbContext();
            return await context.EmployeeRoles.AnyAsync(er => er.EmployeeRoleID == employeeRoleId);
        }

        public static async Task<bool> ExistsByPhoneNumber(string phoneNumber)
        {
            using var context = new GymDbContext();
            return await context.Persons.AnyAsync(p => p.PhoneNumber == phoneNumber);
        }

        public static async Task<bool> ExistsByEmail(string email)
        {
            using var context = new GymDbContext();
            return await context.Persons.AnyAsync(p => p.Email == email);
        }

        public static async Task<bool> ExistsByNationalID(string nationalID)
        {
            using var context = new GymDbContext();
            return await context.Persons.AnyAsync(p => p.NationalID == nationalID);
        }

        public static async Task<(List<EmployeeDTO> Items, int TotalCount)> GetEmployeesPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.Employees.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.EmployeeID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EmployeeDTO(e.EmployeeID, e.PersonID, e.EmployeeRoleID, e.HireDate, e.IsActive))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
