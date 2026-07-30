using GMS.Business.Common;
using GMS.DataAccess.DTOs.InvoiceItem;
using GMS.DataAccess.EntityData.InvoiceItem;

namespace GMS.Business.Validation.InvoiceItem
{
    public static class InvoiceItemValidation
    {
        public static Result ValidateAddInvoiceItem(InvoiceItemDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.InvoiceItemDataRequired);

            if (dto.InvoiceID <= 0)
                return Result.Fail(Messages.InvalidInvoiceID);

            if (dto.ProductID <= 0)
                return Result.Fail(Messages.InvalidProductID);

            if (dto.Quantity <= 0)
                return Result.Fail(Messages.InvoiceItemQuantityInvalid);

            if (dto.UnitPrice < 0)
                return Result.Fail(Messages.ProductPriceInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateInvoiceItem(InvoiceItemDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.InvoiceItemDataRequired);

            if (dto.InvoiceItemID <= 0)
                return Result.Fail(Messages.InvalidInvoiceItemID);

            if (dto.InvoiceID <= 0)
                return Result.Fail(Messages.InvalidInvoiceID);

            if (dto.ProductID <= 0)
                return Result.Fail(Messages.InvalidProductID);

            if (dto.Quantity <= 0)
                return Result.Fail(Messages.InvoiceItemQuantityInvalid);

            if (dto.UnitPrice < 0)
                return Result.Fail(Messages.ProductPriceInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateInvoiceItemAsync(InvoiceItemDTO dto)
        {
            var basicValidation = ValidateUpdateInvoiceItem(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await InvoiceItemData.Exists(dto.InvoiceItemID))
                return Result.Fail(Messages.InvoiceItemNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteInvoiceItemAsync(int invoiceItemId)
        {
            if (invoiceItemId <= 0)
                return Result.Fail(Messages.InvalidInvoiceItemID);

            if (!await InvoiceItemData.Exists(invoiceItemId))
                return Result.Fail(Messages.InvoiceItemNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetInvoiceItemAsync(int invoiceItemId)
        {
            if (invoiceItemId <= 0)
                return Result.Fail(Messages.InvalidInvoiceItemID);

            if (!await InvoiceItemData.Exists(invoiceItemId))
                return Result.Fail(Messages.InvoiceItemNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
