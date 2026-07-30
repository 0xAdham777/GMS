using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.CoachSpecialization;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.CoachSpecialization
{
    public static class CoachSpecializationData
    {
        public static async Task<CoachSpecializationDTO?> GetCoachSpecializationById(int coachSpecializationId)
        {
            using var context = new GymDbContext();

            var coachSpecialization = await context.CoachSpecializations
                .Where(cs => cs.CoachSpecializationID == coachSpecializationId)
                .Select(cs => new CoachSpecializationDTO(
                    cs.CoachSpecializationID,
                    cs.CoachID,
                    cs.SpecializationTypeID
                ))
                .FirstOrDefaultAsync();

            return coachSpecialization;
        }

        public static async Task<List<CoachSpecializationDTO>> GetAllCoachSpecializations()
        {
            using var context = new GymDbContext();

            return await context.CoachSpecializations
                .Select(cs => new CoachSpecializationDTO(
                    cs.CoachSpecializationID,
                    cs.CoachID,
                    cs.SpecializationTypeID
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewCoachSpecialization(CoachSpecializationDTO dto)
        {
            using var context = new GymDbContext();

            var coachSpecialization = new Database.CoachSpecialization
            {
                CoachID = dto.CoachID,
                SpecializationTypeID = dto.SpecializationTypeID
            };

            await context.CoachSpecializations.AddAsync(coachSpecialization);
            await context.SaveChangesAsync();

            return coachSpecialization.CoachSpecializationID;
        }

        public static async Task<bool> UpdateCoachSpecialization(CoachSpecializationDTO dto)
        {
            using var context = new GymDbContext();

            var coachSpecialization = await context.CoachSpecializations.FindAsync(dto.CoachSpecializationID);

            if (coachSpecialization == null)
                return false;

            coachSpecialization.CoachID = dto.CoachID;
            coachSpecialization.SpecializationTypeID = dto.SpecializationTypeID;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteCoachSpecialization(int coachSpecializationId)
        {
            using var context = new GymDbContext();

            var coachSpecialization = await context.CoachSpecializations
                .FirstOrDefaultAsync(cs => cs.CoachSpecializationID == coachSpecializationId);

            if (coachSpecialization == null)
                return false;

            context.CoachSpecializations.Remove(coachSpecialization);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int coachSpecializationId)
        {
            using var context = new GymDbContext();
            return await context.CoachSpecializations.AnyAsync(cs => cs.CoachSpecializationID == coachSpecializationId);
        }

        public static async Task<bool> ExistsByCoachAndSpecialization(int coachId, int specializationTypeId)
        {
            using var context = new GymDbContext();
            return await context.CoachSpecializations.AnyAsync(cs => cs.CoachID == coachId && cs.SpecializationTypeID == specializationTypeId);
        }

        public static async Task<bool> ExistsByCoachAndSpecializationExcept(int coachId, int specializationTypeId, int coachSpecializationId)
        {
            using var context = new GymDbContext();
            return await context.CoachSpecializations.AnyAsync(cs => cs.CoachID == coachId && cs.SpecializationTypeID == specializationTypeId && cs.CoachSpecializationID != coachSpecializationId);
        }

        public static async Task<bool> IsValidCoach(int coachId)
        {
            using var context = new GymDbContext();
            return await context.Coaches.AnyAsync(c => c.CoachID == coachId);
        }

        public static async Task<bool> IsValidSpecializationType(int specializationTypeId)
        {
            using var context = new GymDbContext();
            return await context.SpecializationTypes.AnyAsync(st => st.SpecializationTypeID == specializationTypeId);
        }

        public static async Task<(List<CoachSpecializationDTO> Items, int TotalCount)> GetCoachSpecializationsPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.CoachSpecializations.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.CoachSpecializationID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new CoachSpecializationDTO(e.CoachSpecializationID, e.CoachID, e.SpecializationTypeID))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
