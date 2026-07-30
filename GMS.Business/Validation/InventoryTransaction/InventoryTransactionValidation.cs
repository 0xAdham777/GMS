using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.InventoryTransaction;
using GMS.DataAccess.EntityData.InventoryTransaction;
using GMS.DataAccess.Global.Enums;
using Microsoft.EntityFrameworkCore;

namespace GMS.Business.Validation.InventoryTransaction
{
    public static class InventoryTransactionValidation
    {
        public static Result ValidateAddInventoryTransaction(InventoryTransactionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.InventoryTransactionDataRequired);

            if (dto.ProductID <= 0)
                return Result.Fail(Messages.InvalidProductID);

            if (!Enum.IsDefined(typeof(TransactionType), dto.TransactionType))
                return Result.Fail(Messages.InvalidTransactionType);

            if (dto.Quantity <= 0)
                return Result.Fail(Messages.InventoryTransactionQuantityInvalid);

            if (dto.CreatedByUserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddInventoryTransactionAsync(InventoryTransactionDTO dto)
        {
            var basicValidation = ValidateAddInventoryTransaction(dto);
            if (!basicValidation.Success)
                return basicValidation;

            using var context = new GymDbContext();
            if (!await context.Products.AnyAsync(p => p.ProductID == dto.ProductID))
                return Result.Fail(Messages.ProductNotFound);

            if (!await context.Users.AnyAsync(u => u.UserID == dto.CreatedByUserID))
                return Result.Fail(Messages.UserNotFound);

            if (dto.TransactionType == TransactionType.StockRemoval)
            {
                var product = await context.Products.FindAsync(dto.ProductID);
                if (product != null && product.QuantityInStock < dto.Quantity)
                    return Result.Fail(Messages.InsufficientStock);
            }

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateInventoryTransaction(InventoryTransactionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.InventoryTransactionDataRequired);

            if (dto.InventoryTransactionID <= 0)
                return Result.Fail(Messages.InvalidInventoryTransactionID);

            if (dto.ProductID <= 0)
                return Result.Fail(Messages.InvalidProductID);

            if (!Enum.IsDefined(typeof(TransactionType), dto.TransactionType))
                return Result.Fail(Messages.InvalidTransactionType);

            if (dto.Quantity <= 0)
                return Result.Fail(Messages.InventoryTransactionQuantityInvalid);

            if (dto.CreatedByUserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateInventoryTransactionAsync(InventoryTransactionDTO dto)
        {
            var basicValidation = ValidateUpdateInventoryTransaction(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await InventoryTransactionData.Exists(dto.InventoryTransactionID))
                return Result.Fail(Messages.InventoryTransactionNotFound);

            using var context = new GymDbContext();
            if (!await context.Products.AnyAsync(p => p.ProductID == dto.ProductID))
                return Result.Fail(Messages.ProductNotFound);

            if (!await context.Users.AnyAsync(u => u.UserID == dto.CreatedByUserID))
                return Result.Fail(Messages.UserNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteInventoryTransactionAsync(int inventoryTransactionId)
        {
            if (inventoryTransactionId <= 0)
                return Result.Fail(Messages.InvalidInventoryTransactionID);

            if (!await InventoryTransactionData.Exists(inventoryTransactionId))
                return Result.Fail(Messages.InventoryTransactionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetInventoryTransactionAsync(int inventoryTransactionId)
        {
            if (inventoryTransactionId <= 0)
                return Result.Fail(Messages.InvalidInventoryTransactionID);

            if (!await InventoryTransactionData.Exists(inventoryTransactionId))
                return Result.Fail(Messages.InventoryTransactionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
