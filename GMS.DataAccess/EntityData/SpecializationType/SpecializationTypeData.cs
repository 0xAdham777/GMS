using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.SpecializationType;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.SpecializationType
{
    public static class SpecializationTypeData
    {
        public static async Task<SpecializationTypeDTO?> GetSpecializationTypeById(int specializationTypeId)
        {
            using var context = new GymDbContext();

            var specializationType = await context.SpecializationTypes
                .Where(s => s.SpecializationTypeID == specializationTypeId)
                .Select(s => new SpecializationTypeDTO(
                    s.SpecializationTypeID,
                    s.SpecializationName,
                    s.Description
                ))
                .FirstOrDefaultAsync();

            return specializationType;
        }

        public static async Task<List<SpecializationTypeDTO>> GetAllSpecializationTypes()
        {
            using var context = new GymDbContext();

            return await context.SpecializationTypes
                .Select(s => new SpecializationTypeDTO(
                    s.SpecializationTypeID,
                    s.SpecializationName,
                    s.Description
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewSpecializationType(SpecializationTypeDTO dto)
        {
            using var context = new GymDbContext();

            var specializationType = new Database.SpecializationType
            {
                SpecializationName = dto.SpecializationName,
                Description = dto.Description
            };

            await context.SpecializationTypes.AddAsync(specializationType);

            await context.SaveChangesAsync();

            return specializationType.SpecializationTypeID;
        }

        public static async Task<bool> UpdateSpecializationType(SpecializationTypeDTO dto)
        {
            using var context = new GymDbContext();

            var specializationType = await context.SpecializationTypes.FindAsync(dto.SpecializationTypeID);

            if (specializationType == null)
                return false;

            specializationType.SpecializationName = dto.SpecializationName;
            specializationType.Description = dto.Description;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteSpecializationType(int specializationTypeId)
        {
            using var context = new GymDbContext();

            var specializationType = await context.SpecializationTypes.FirstOrDefaultAsync(s => s.SpecializationTypeID == specializationTypeId);

            if (specializationType == null)
                return false;

            context.SpecializationTypes.Remove(specializationType);

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int specializationTypeId)
        {
            using var context = new GymDbContext();
            return await context.SpecializationTypes.AnyAsync(s => s.SpecializationTypeID == specializationTypeId);
        }

        public static async Task<bool> ExistsByName(string specializationName)
        {
            using var context = new GymDbContext();
            return await context.SpecializationTypes.AnyAsync(s => s.SpecializationName == specializationName);
        }

        public static async Task<bool> ExistsByNameExcept(string specializationName, int specializationTypeId)
        {
            using var context = new GymDbContext();
            return await context.SpecializationTypes.AnyAsync(s => s.SpecializationName == specializationName && s.SpecializationTypeID != specializationTypeId);
        }

        public static async Task<bool> IsReferencedByCoachSpecializations(int specializationTypeId)
        {
            using var context = new GymDbContext();
            return await context.CoachSpecializations.AnyAsync(cs => cs.SpecializationTypeID == specializationTypeId);
        }

        public static async Task<(List<SpecializationTypeDTO> Items, int TotalCount)> GetSpecializationTypesPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.SpecializationTypes.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.SpecializationTypeID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new SpecializationTypeDTO(e.SpecializationTypeID, e.SpecializationName, e.Description))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
