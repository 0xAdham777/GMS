using GMS.Business.Common;
using GMS.DataAccess.DTOs.InvoiceItem;
using GMS.DataAccess.EntityData.InvoiceItem;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class InvoiceItem
    {
        public enMode Mode = enMode.AddNew;

        public int InvoiceItemID { get; set; }
        public int InvoiceID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public InvoiceItemDTO IIDTO
        {
            get { return new InvoiceItemDTO(InvoiceItemID, InvoiceID, ProductID, Quantity, UnitPrice); }
        }

        private readonly InvoiceItemDTO? _OldInvoiceItemDTO;

        public InvoiceItem(InvoiceItemDTO dto, enMode cMode = enMode.AddNew)
        {
            InvoiceItemID = dto.InvoiceItemID;
            InvoiceID = dto.InvoiceID;
            ProductID = dto.ProductID;
            Quantity = dto.Quantity;
            UnitPrice = dto.UnitPrice;

            if (cMode == enMode.Update)
            {
                _OldInvoiceItemDTO = new InvoiceItemDTO(dto.InvoiceItemID, dto.InvoiceID, dto.ProductID,
                    dto.Quantity, dto.UnitPrice);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewInvoiceItem()
        {
            try
            {
                InvoiceItemID = await InvoiceItemData.AddNewInvoiceItem(IIDTO);

                if (InvoiceItemID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.InvoiceItemAdded, InvoiceItemID);
        }

        private async Task<Result> _UpdateInvoiceItem()
        {
            try
            {
                bool updated = await InvoiceItemData.UpdateInvoiceItem(IIDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.InvoiceItemUpdated);
        }

        public static async Task<List<InvoiceItemDTO>> GetAllInvoiceItems()
        {
            return await InvoiceItemData.GetAllInvoiceItems();
        }

        public static async Task<List<InvoiceItemDTO>> GetByInvoiceId(int invoiceId)
        {
            return await InvoiceItemData.GetByInvoiceId(invoiceId);
        }

        public static async Task<InvoiceItem?> Find(int invoiceItemId)
        {
            var dto = await InvoiceItemData.GetInvoiceItemById(invoiceItemId);

            if (dto != null)
                return new InvoiceItem(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewInvoiceItem();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateInvoiceItem();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int invoiceItemId)
        {
            try
            {
                bool deleted = await InvoiceItemData.DeleteInvoiceItem(invoiceItemId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.InvoiceItemDeleted);
        }

        public static async Task<bool> Exists(int invoiceItemId)
        {
            return await InvoiceItemData.Exists(invoiceItemId);
        }

        public static async Task<(List<InvoiceItemDTO> Items, int TotalCount)> GetInvoiceItemsPage(int pageNumber, int pageSize)
        {
            return await InvoiceItemData.GetInvoiceItemsPage(pageNumber, pageSize);
        }
    }
}
