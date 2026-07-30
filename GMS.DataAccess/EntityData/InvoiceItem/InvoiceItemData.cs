using GMS.DataAccess.Database;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.InvoiceItem;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.InvoiceItem
{
    public static class InvoiceItemData
    {
        public static async Task<InvoiceItemDTO?> GetInvoiceItemById(int invoiceItemId)
        {
            using var context = new GymDbContext();

            var invoiceItem = await context.InvoiceItems
                .Where(ii => ii.InvoiceItemID == invoiceItemId)
                .Select(ii => new InvoiceItemDTO(
                    ii.InvoiceItemID,
                    ii.InvoiceID,
                    ii.ProductID,
                    ii.Quantity,
                    ii.UnitPrice
                ))
                .FirstOrDefaultAsync();

            return invoiceItem;
        }

        public static async Task<List<InvoiceItemDTO>> GetAllInvoiceItems()
        {
            using var context = new GymDbContext();

            return await context.InvoiceItems
                .Select(ii => new InvoiceItemDTO(
                    ii.InvoiceItemID,
                    ii.InvoiceID,
                    ii.ProductID,
                    ii.Quantity,
                    ii.UnitPrice
                ))
                .ToListAsync();
        }

        public static async Task<List<InvoiceItemDTO>> GetByInvoiceId(int invoiceId)
        {
            using var context = new GymDbContext();

            return await context.InvoiceItems
                .Where(ii => ii.InvoiceID == invoiceId)
                .Select(ii => new InvoiceItemDTO(
                    ii.InvoiceItemID,
                    ii.InvoiceID,
                    ii.ProductID,
                    ii.Quantity,
                    ii.UnitPrice
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewInvoiceItem(InvoiceItemDTO dto)
        {
            using var context = new GymDbContext();

            var invoiceItem = new Database.InvoiceItem
            {
                InvoiceID = dto.InvoiceID,
                ProductID = dto.ProductID,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice
            };

            await context.InvoiceItems.AddAsync(invoiceItem);
            await context.SaveChangesAsync();

            return invoiceItem.InvoiceItemID;
        }

        public static async Task<bool> UpdateInvoiceItem(InvoiceItemDTO dto)
        {
            using var context = new GymDbContext();

            var invoiceItem = await context.InvoiceItems.FindAsync(dto.InvoiceItemID);

            if (invoiceItem == null)
                return false;

            invoiceItem.InvoiceID = dto.InvoiceID;
            invoiceItem.ProductID = dto.ProductID;
            invoiceItem.Quantity = dto.Quantity;
            invoiceItem.UnitPrice = dto.UnitPrice;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteInvoiceItem(int invoiceItemId)
        {
            using var context = new GymDbContext();

            var invoiceItem = await context.InvoiceItems.FirstOrDefaultAsync(ii => ii.InvoiceItemID == invoiceItemId);

            if (invoiceItem == null)
                return false;

            context.InvoiceItems.Remove(invoiceItem);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int invoiceItemId)
        {
            using var context = new GymDbContext();
            return await context.InvoiceItems.AnyAsync(ii => ii.InvoiceItemID == invoiceItemId);
        }

        public static async Task<(List<InvoiceItemDTO> Items, int TotalCount)> GetInvoiceItemsPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.InvoiceItems.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.InvoiceItemID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new InvoiceItemDTO(e.InvoiceItemID, e.InvoiceID, e.ProductID, e.Quantity, e.UnitPrice))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
