using GMS.DataAccess.Database;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.InvoiceSubscription;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.InvoiceSubscription
{
    public static class InvoiceSubscriptionData
    {
        public static async Task<InvoiceSubscriptionDTO?> GetInvoiceSubscriptionById(int invoiceSubscriptionId)
        {
            using var context = new GymDbContext();

            var invoiceSubscription = await context.InvoiceSubscriptions
                .Where(ins => ins.InvoiceSubscriptionID == invoiceSubscriptionId)
                .Select(ins => new InvoiceSubscriptionDTO(
                    ins.InvoiceSubscriptionID,
                    ins.InvoiceID,
                    ins.SubscriptionPlanID,
                    ins.Quantity,
                    ins.UnitPrice
                ))
                .FirstOrDefaultAsync();

            return invoiceSubscription;
        }

        public static async Task<List<InvoiceSubscriptionDTO>> GetAllInvoiceSubscriptions()
        {
            using var context = new GymDbContext();

            return await context.InvoiceSubscriptions
                .Select(ins => new InvoiceSubscriptionDTO(
                    ins.InvoiceSubscriptionID,
                    ins.InvoiceID,
                    ins.SubscriptionPlanID,
                    ins.Quantity,
                    ins.UnitPrice
                ))
                .ToListAsync();
        }

        public static async Task<List<InvoiceSubscriptionDTO>> GetByInvoiceId(int invoiceId)
        {
            using var context = new GymDbContext();

            return await context.InvoiceSubscriptions
                .Where(ins => ins.InvoiceID == invoiceId)
                .Select(ins => new InvoiceSubscriptionDTO(
                    ins.InvoiceSubscriptionID,
                    ins.InvoiceID,
                    ins.SubscriptionPlanID,
                    ins.Quantity,
                    ins.UnitPrice
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewInvoiceSubscription(InvoiceSubscriptionDTO dto)
        {
            using var context = new GymDbContext();

            var invoiceSubscription = new Database.InvoiceSubscription
            {
                InvoiceID = dto.InvoiceID,
                SubscriptionPlanID = dto.SubscriptionPlanID,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice
            };

            await context.InvoiceSubscriptions.AddAsync(invoiceSubscription);
            await context.SaveChangesAsync();

            return invoiceSubscription.InvoiceSubscriptionID;
        }

        public static async Task<bool> UpdateInvoiceSubscription(InvoiceSubscriptionDTO dto)
        {
            using var context = new GymDbContext();

            var invoiceSubscription = await context.InvoiceSubscriptions.FindAsync(dto.InvoiceSubscriptionID);

            if (invoiceSubscription == null)
                return false;

            invoiceSubscription.InvoiceID = dto.InvoiceID;
            invoiceSubscription.SubscriptionPlanID = dto.SubscriptionPlanID;
            invoiceSubscription.Quantity = dto.Quantity;
            invoiceSubscription.UnitPrice = dto.UnitPrice;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteInvoiceSubscription(int invoiceSubscriptionId)
        {
            using var context = new GymDbContext();

            var invoiceSubscription = await context.InvoiceSubscriptions.FirstOrDefaultAsync(ins => ins.InvoiceSubscriptionID == invoiceSubscriptionId);

            if (invoiceSubscription == null)
                return false;

            context.InvoiceSubscriptions.Remove(invoiceSubscription);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int invoiceSubscriptionId)
        {
            using var context = new GymDbContext();
            return await context.InvoiceSubscriptions.AnyAsync(ins => ins.InvoiceSubscriptionID == invoiceSubscriptionId);
        }

        public static async Task<(List<InvoiceSubscriptionDTO> Items, int TotalCount)> GetInvoiceSubscriptionsPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.InvoiceSubscriptions.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.InvoiceSubscriptionID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new InvoiceSubscriptionDTO(e.InvoiceSubscriptionID, e.InvoiceID, e.SubscriptionPlanID, e.Quantity, e.UnitPrice))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
