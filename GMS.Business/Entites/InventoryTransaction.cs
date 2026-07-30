using GMS.Business.Common;
using GMS.DataAccess.DTOs.InventoryTransaction;
using GMS.DataAccess.EntityData.InventoryTransaction;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class InventoryTransaction
    {
        public enMode Mode = enMode.AddNew;

        public int InventoryTransactionID { get; set; }
        public int ProductID { get; set; }
        public TransactionType TransactionType { get; set; }
        public int Quantity { get; set; }
        public DateTime TransactionDate { get; set; }
        public int CreatedByUserID { get; set; }
        public string? Notes { get; set; }

        public InventoryTransactionDTO ITDTO
        {
            get { return new InventoryTransactionDTO(InventoryTransactionID, ProductID, TransactionType, Quantity, TransactionDate, CreatedByUserID, Notes); }
        }

        private readonly InventoryTransactionDTO? _OldInventoryTransactionDTO;

        public InventoryTransaction(InventoryTransactionDTO dto, enMode cMode = enMode.AddNew)
        {
            InventoryTransactionID = dto.InventoryTransactionID;
            ProductID = dto.ProductID;
            TransactionType = dto.TransactionType;
            Quantity = dto.Quantity;
            TransactionDate = dto.TransactionDate;
            CreatedByUserID = dto.CreatedByUserID;
            Notes = dto.Notes;

            if (cMode == enMode.Update)
            {
                _OldInventoryTransactionDTO = new InventoryTransactionDTO(dto.InventoryTransactionID, dto.ProductID, dto.TransactionType, dto.Quantity, dto.TransactionDate, dto.CreatedByUserID, dto.Notes);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewInventoryTransaction()
        {
            try
            {
                InventoryTransactionID = await InventoryTransactionData.AddNewInventoryTransaction(ITDTO);

                if (InventoryTransactionID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.InventoryTransactionAdded, InventoryTransactionID);
        }

        private async Task<Result> _UpdateInventoryTransaction()
        {
            try
            {
                bool updated = await InventoryTransactionData.UpdateInventoryTransaction(ITDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.InventoryTransactionUpdated);
        }

        public static async Task<List<InventoryTransactionDTO>> GetAllInventoryTransactions()
        {
            return await InventoryTransactionData.GetAllInventoryTransactions();
        }

        public static async Task<List<InventoryTransactionDTO>> GetByProductId(int productId)
        {
            return await InventoryTransactionData.GetByProductId(productId);
        }

        public static async Task<InventoryTransaction?> Find(int inventoryTransactionId)
        {
            var dto = await InventoryTransactionData.GetInventoryTransactionById(inventoryTransactionId);

            if (dto != null)
                return new InventoryTransaction(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewInventoryTransaction();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateInventoryTransaction();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int inventoryTransactionId)
        {
            try
            {
                bool deleted = await InventoryTransactionData.DeleteInventoryTransaction(inventoryTransactionId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.InventoryTransactionDeleted);
        }

        public static async Task<bool> Exists(int inventoryTransactionId)
        {
            return await InventoryTransactionData.Exists(inventoryTransactionId);
        }

        public static async Task<(List<InventoryTransactionDTO> Items, int TotalCount)> GetInventoryTransactionsPage(int pageNumber, int pageSize)
        {
            return await InventoryTransactionData.GetInventoryTransactionsPage(pageNumber, pageSize);
        }
    }
}
