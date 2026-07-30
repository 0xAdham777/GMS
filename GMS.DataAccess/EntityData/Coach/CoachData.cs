using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Coach;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.Coach
{
    public static class CoachData
    {
        public static async Task<CoachDTO?> GetCoachById(int coachId)
        {
            using var context = new GymDbContext();

            var coach = await context.Coaches
                .Where(c => c.CoachID == coachId)
                .Select(c => new CoachDTO(
                    c.CoachID,
                    c.EmployeeID,
                    c.Bio
                ))
                .FirstOrDefaultAsync();

            return coach;
        }

        public static async Task<List<CoachDTO>> GetAllCoaches()
        {
            using var context = new GymDbContext();

            return await context.Coaches
                .Select(c => new CoachDTO(
                    c.CoachID,
                    c.EmployeeID,
                    c.Bio
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewCoach(CoachDTO dto)
        {
            using var context = new GymDbContext();

            var coach = new Database.Coach
            {
                EmployeeID = dto.EmployeeID,
                Bio = dto.Bio
            };

            await context.Coaches.AddAsync(coach);
            await context.SaveChangesAsync();

            return coach.CoachID;
        }

        public static async Task<bool> UpdateCoach(CoachDTO dto)
        {
            using var context = new GymDbContext();

            var coach = await context.Coaches.FindAsync(dto.CoachID);

            if (coach == null)
                return false;

            coach.EmployeeID = dto.EmployeeID;
            coach.Bio = dto.Bio;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteCoach(int coachId)
        {
            using var context = new GymDbContext();

            var coach = await context.Coaches.FirstOrDefaultAsync(c => c.CoachID == coachId);

            if (coach == null)
                return false;

            context.Coaches.Remove(coach);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int coachId)
        {
            using var context = new GymDbContext();
            return await context.Coaches.AnyAsync(c => c.CoachID == coachId);
        }

        public static async Task<bool> ExistsByEmployeeId(int employeeId)
        {
            using var context = new GymDbContext();
            return await context.Coaches.AnyAsync(c => c.EmployeeID == employeeId);
        }

        public static async Task<bool> ExistsByEmployeeIdExcept(int employeeId, int coachId)
        {
            using var context = new GymDbContext();
            return await context.Coaches.AnyAsync(c => c.EmployeeID == employeeId && c.CoachID != coachId);
        }

        public static async Task<bool> IsValidEmployee(int employeeId)
        {
            using var context = new GymDbContext();
            return await context.Employees.AnyAsync(e => e.EmployeeID == employeeId);
        }

        public static async Task<List<CoachDTO>> Search(string value)
        {
            using var context = new GymDbContext();

            var searchValue = value.Trim().ToLower();

            return await context.Coaches
                .Where(c =>
                    (c.Bio != null && c.Bio.ToLower().Contains(searchValue))
                )
                .Select(c => new CoachDTO(
                    c.CoachID,
                    c.EmployeeID,
                    c.Bio
                ))
                .ToListAsync();
        }

        public static async Task<(List<CoachDTO> Items, int TotalCount)> GetCoachesPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.Coaches.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.CoachID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new CoachDTO(e.CoachID, e.EmployeeID, e.Bio))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
