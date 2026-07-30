using GMS.DataAccess.Database;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Subscription;
using GMS.DataAccess.Global.Enums;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.Subscription
{
    public static class SubscriptionData
    {
        public static async Task<SubscriptionDTO?> GetSubscriptionById(int subscriptionId)
        {
            using var context = new GymDbContext();

            var subscription = await context.Subscriptions
                .Where(s => s.SubscriptionID == subscriptionId)
                .Select(s => new SubscriptionDTO(
                    s.SubscriptionID,
                    s.MemberID,
                    s.SubscriptionPlanID,
                    s.StartDate,
                    s.EndDate,
                    s.RemainingSessions,
                    s.Status
                ))
                .FirstOrDefaultAsync();

            return subscription;
        }

        public static async Task<List<SubscriptionDTO>> GetAllSubscriptions()
        {
            using var context = new GymDbContext();

            return await context.Subscriptions
                .Select(s => new SubscriptionDTO(
                    s.SubscriptionID,
                    s.MemberID,
                    s.SubscriptionPlanID,
                    s.StartDate,
                    s.EndDate,
                    s.RemainingSessions,
                    s.Status
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewSubscription(SubscriptionDTO dto)
        {
            using var context = new GymDbContext();

            var subscription = new Database.Subscription
            {
                MemberID = dto.MemberID,
                SubscriptionPlanID = dto.SubscriptionPlanID,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                RemainingSessions = dto.RemainingSessions,
                Status = dto.Status
            };

            await context.Subscriptions.AddAsync(subscription);
            await context.SaveChangesAsync();

            return subscription.SubscriptionID;
        }

        public static async Task<bool> UpdateSubscription(SubscriptionDTO dto)
        {
            using var context = new GymDbContext();

            var subscription = await context.Subscriptions.FindAsync(dto.SubscriptionID);

            if (subscription == null)
                return false;

            subscription.MemberID = dto.MemberID;
            subscription.SubscriptionPlanID = dto.SubscriptionPlanID;
            subscription.StartDate = dto.StartDate;
            subscription.EndDate = dto.EndDate;
            subscription.RemainingSessions = dto.RemainingSessions;
            subscription.Status = dto.Status;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteSubscription(int subscriptionId)
        {
            using var context = new GymDbContext();

            var subscription = await context.Subscriptions.FirstOrDefaultAsync(s => s.SubscriptionID == subscriptionId);

            if (subscription == null)
                return false;

            context.Subscriptions.Remove(subscription);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int subscriptionId)
        {
            using var context = new GymDbContext();
            return await context.Subscriptions.AnyAsync(s => s.SubscriptionID == subscriptionId);
        }

        public static async Task<bool> ExistsByMemberId(int memberId)
        {
            using var context = new GymDbContext();
            return await context.Subscriptions.AnyAsync(s => s.MemberID == memberId);
        }

        public static async Task<(List<SubscriptionDTO> Items, int TotalCount)> GetSubscriptionsPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.Subscriptions.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.SubscriptionID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new SubscriptionDTO(e.SubscriptionID, e.MemberID, e.SubscriptionPlanID, e.StartDate, e.EndDate, e.RemainingSessions, e.Status))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
