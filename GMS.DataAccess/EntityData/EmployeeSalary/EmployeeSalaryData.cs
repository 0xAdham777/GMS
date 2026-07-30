using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.EmployeeSalary;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.EmployeeSalary
{
    public static class EmployeeSalaryData
    {
        public static async Task<EmployeeSalaryDTO?> GetEmployeeSalaryById(int employeeSalaryId)
        {
            using var context = new GymDbContext();

            var employeeSalary = await context.EmployeeSalaries
                .Where(es => es.EmployeeSalaryID == employeeSalaryId)
                .Select(es => new EmployeeSalaryDTO(
                    es.EmployeeSalaryID,
                    es.EmployeeID,
                    es.Salary,
                    es.StartDate,
                    es.EndDate,
                    es.CreatedByUserID
                ))
                .FirstOrDefaultAsync();

            return employeeSalary;
        }

        public static async Task<List<EmployeeSalaryDTO>> GetAllEmployeeSalaries()
        {
            using var context = new GymDbContext();

            return await context.EmployeeSalaries
                .Select(es => new EmployeeSalaryDTO(
                    es.EmployeeSalaryID,
                    es.EmployeeID,
                    es.Salary,
                    es.StartDate,
                    es.EndDate,
                    es.CreatedByUserID
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewEmployeeSalary(EmployeeSalaryDTO dto)
        {
            using var context = new GymDbContext();

            var employeeSalary = new Database.EmployeeSalary
            {
                EmployeeID = dto.EmployeeID,
                Salary = dto.Salary,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                CreatedByUserID = dto.CreatedByUserID
            };

            await context.EmployeeSalaries.AddAsync(employeeSalary);

            await context.SaveChangesAsync();

            return employeeSalary.EmployeeSalaryID;
        }

        public static async Task<bool> UpdateEmployeeSalary(EmployeeSalaryDTO dto)
        {
            using var context = new GymDbContext();

            var employeeSalary = await context.EmployeeSalaries.FindAsync(dto.EmployeeSalaryID);

            if (employeeSalary == null)
                return false;

            employeeSalary.EmployeeID = dto.EmployeeID;
            employeeSalary.Salary = dto.Salary;
            employeeSalary.StartDate = dto.StartDate;
            employeeSalary.EndDate = dto.EndDate;
            employeeSalary.CreatedByUserID = dto.CreatedByUserID;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteEmployeeSalary(int employeeSalaryId)
        {
            using var context = new GymDbContext();

            var employeeSalary = await context.EmployeeSalaries.FirstOrDefaultAsync(es => es.EmployeeSalaryID == employeeSalaryId);

            if (employeeSalary == null)
                return false;

            context.EmployeeSalaries.Remove(employeeSalary);

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int employeeSalaryId)
        {
            using var context = new GymDbContext();
            return await context.EmployeeSalaries.AnyAsync(es => es.EmployeeSalaryID == employeeSalaryId);
        }

        public static async Task<bool> IsValidEmployee(int employeeId)
        {
            using var context = new GymDbContext();
            return await context.Employees.AnyAsync(e => e.EmployeeID == employeeId);
        }

        public static async Task<bool> IsValidUser(int userId)
        {
            using var context = new GymDbContext();
            return await context.Users.AnyAsync(u => u.UserID == userId);
        }

        public static async Task<(List<EmployeeSalaryDTO> Items, int TotalCount)> GetEmployeeSalariesPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.EmployeeSalaries.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.EmployeeSalaryID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new EmployeeSalaryDTO(e.EmployeeSalaryID, e.EmployeeID, e.Salary, e.StartDate, e.EndDate, e.CreatedByUserID))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
