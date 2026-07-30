using GMS.DataAccess.Database;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.SubscriptionPlan;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.SubscriptionPlan
{
    public static class SubscriptionPlanData
    {
        public static async Task<SubscriptionPlanDTO?> GetSubscriptionPlanById(int subscriptionPlanId)
        {
            using var context = new GymDbContext();

            var plan = await context.SubscriptionPlans
                .Where(sp => sp.SubscriptionPlanID == subscriptionPlanId)
                .Select(sp => new SubscriptionPlanDTO(
                    sp.SubscriptionPlanID,
                    sp.PlanName,
                    sp.DurationDays,
                    sp.NumberOfSessions,
                    sp.Price,
                    sp.Description
                ))
                .FirstOrDefaultAsync();

            return plan;
        }

        public static async Task<List<SubscriptionPlanDTO>> GetAllSubscriptionPlans()
        {
            using var context = new GymDbContext();

            return await context.SubscriptionPlans
                .Select(sp => new SubscriptionPlanDTO(
                    sp.SubscriptionPlanID,
                    sp.PlanName,
                    sp.DurationDays,
                    sp.NumberOfSessions,
                    sp.Price,
                    sp.Description
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewSubscriptionPlan(SubscriptionPlanDTO dto)
        {
            using var context = new GymDbContext();

            var plan = new Database.SubscriptionPlan
            {
                PlanName = dto.PlanName,
                DurationDays = dto.DurationDays,
                NumberOfSessions = dto.NumberOfSessions,
                Price = dto.Price,
                Description = dto.Description
            };

            await context.SubscriptionPlans.AddAsync(plan);
            await context.SaveChangesAsync();

            return plan.SubscriptionPlanID;
        }

        public static async Task<bool> UpdateSubscriptionPlan(SubscriptionPlanDTO dto)
        {
            using var context = new GymDbContext();

            var plan = await context.SubscriptionPlans.FindAsync(dto.SubscriptionPlanID);

            if (plan == null)
                return false;

            plan.PlanName = dto.PlanName;
            plan.DurationDays = dto.DurationDays;
            plan.NumberOfSessions = dto.NumberOfSessions;
            plan.Price = dto.Price;
            plan.Description = dto.Description;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteSubscriptionPlan(int subscriptionPlanId)
        {
            using var context = new GymDbContext();

            var plan = await context.SubscriptionPlans.FirstOrDefaultAsync(sp => sp.SubscriptionPlanID == subscriptionPlanId);

            if (plan == null)
                return false;

            context.SubscriptionPlans.Remove(plan);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int subscriptionPlanId)
        {
            using var context = new GymDbContext();
            return await context.SubscriptionPlans.AnyAsync(sp => sp.SubscriptionPlanID == subscriptionPlanId);
        }

        public static async Task<bool> ExistsByPlanName(string planName)
        {
            using var context = new GymDbContext();
            return await context.SubscriptionPlans.AnyAsync(sp => sp.PlanName == planName);
        }

        public static async Task<bool> ExistsByPlanNameExcept(string planName, int subscriptionPlanId)
        {
            using var context = new GymDbContext();
            return await context.SubscriptionPlans.AnyAsync(sp => sp.PlanName == planName && sp.SubscriptionPlanID != subscriptionPlanId);
        }

        public static async Task<bool> IsReferencedBySubscriptions(int subscriptionPlanId)
        {
            using var context = new GymDbContext();
            return await context.Subscriptions.AnyAsync(s => s.SubscriptionPlanID == subscriptionPlanId);
        }

        public static async Task<List<SubscriptionPlanDTO>> Search(string value)
        {
            using var context = new GymDbContext();

            var searchValue = value.Trim().ToLower();

            return await context.SubscriptionPlans
                .Where(sp =>
                    sp.PlanName.ToLower().Contains(searchValue) ||
                    (sp.Description != null && sp.Description.ToLower().Contains(searchValue))
                )
                .Select(sp => new SubscriptionPlanDTO(
                    sp.SubscriptionPlanID,
                    sp.PlanName,
                    sp.DurationDays,
                    sp.NumberOfSessions,
                    sp.Price,
                    sp.Description
                ))
                .ToListAsync();
        }

        public static async Task<(List<SubscriptionPlanDTO> Items, int TotalCount)> GetSubscriptionPlansPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.SubscriptionPlans.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.SubscriptionPlanID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new SubscriptionPlanDTO(e.SubscriptionPlanID, e.PlanName, e.DurationDays, e.NumberOfSessions, e.Price, e.Description))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
