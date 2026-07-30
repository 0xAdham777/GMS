using GMS.DataAccess.Database;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.InventoryTransaction;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.InventoryTransaction
{
    public static class InventoryTransactionData
    {
        public static async Task<InventoryTransactionDTO?> GetInventoryTransactionById(int inventoryTransactionId)
        {
            using var context = new GymDbContext();

            var transaction = await context.InventoryTransactions
                .Where(t => t.InventoryTransactionID == inventoryTransactionId)
                .Select(t => new InventoryTransactionDTO(
                    t.InventoryTransactionID,
                    t.ProductID,
                    t.TransactionType,
                    t.Quantity,
                    t.TransactionDate,
                    t.CreatedByUserID,
                    t.Notes
                ))
                .FirstOrDefaultAsync();

            return transaction;
        }

        public static async Task<List<InventoryTransactionDTO>> GetAllInventoryTransactions()
        {
            using var context = new GymDbContext();

            return await context.InventoryTransactions
                .Select(t => new InventoryTransactionDTO(
                    t.InventoryTransactionID,
                    t.ProductID,
                    t.TransactionType,
                    t.Quantity,
                    t.TransactionDate,
                    t.CreatedByUserID,
                    t.Notes
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewInventoryTransaction(InventoryTransactionDTO dto)
        {
            using var context = new GymDbContext();

            var transaction = new Database.InventoryTransaction
            {
                ProductID = dto.ProductID,
                TransactionType = dto.TransactionType,
                Quantity = dto.Quantity,
                TransactionDate = dto.TransactionDate,
                CreatedByUserID = dto.CreatedByUserID,
                Notes = dto.Notes
            };

            await context.InventoryTransactions.AddAsync(transaction);
            await context.SaveChangesAsync();

            return transaction.InventoryTransactionID;
        }

        public static async Task<bool> UpdateInventoryTransaction(InventoryTransactionDTO dto)
        {
            using var context = new GymDbContext();

            var transaction = await context.InventoryTransactions.FindAsync(dto.InventoryTransactionID);

            if (transaction == null)
                return false;

            transaction.ProductID = dto.ProductID;
            transaction.TransactionType = dto.TransactionType;
            transaction.Quantity = dto.Quantity;
            transaction.TransactionDate = dto.TransactionDate;
            transaction.CreatedByUserID = dto.CreatedByUserID;
            transaction.Notes = dto.Notes;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteInventoryTransaction(int inventoryTransactionId)
        {
            using var context = new GymDbContext();

            var transaction = await context.InventoryTransactions.FirstOrDefaultAsync(t => t.InventoryTransactionID == inventoryTransactionId);

            if (transaction == null)
                return false;

            context.InventoryTransactions.Remove(transaction);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int inventoryTransactionId)
        {
            using var context = new GymDbContext();
            return await context.InventoryTransactions.AnyAsync(t => t.InventoryTransactionID == inventoryTransactionId);
        }

        public static async Task<List<InventoryTransactionDTO>> GetByProductId(int productId)
        {
            using var context = new GymDbContext();

            return await context.InventoryTransactions
                .Where(t => t.ProductID == productId)
                .Select(t => new InventoryTransactionDTO(
                    t.InventoryTransactionID,
                    t.ProductID,
                    t.TransactionType,
                    t.Quantity,
                    t.TransactionDate,
                    t.CreatedByUserID,
                    t.Notes
                ))
                .ToListAsync();
        }

        public static async Task<(List<InventoryTransactionDTO> Items, int TotalCount)> GetInventoryTransactionsPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.InventoryTransactions.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.InventoryTransactionID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new InventoryTransactionDTO(e.InventoryTransactionID, e.ProductID, e.TransactionType, e.Quantity, e.TransactionDate, e.CreatedByUserID, e.Notes))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
