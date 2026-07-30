using GMS.Business.Common;
using GMS.DataAccess.DTOs.InvoiceSubscription;
using GMS.DataAccess.EntityData.InvoiceSubscription;

namespace GMS.Business.Validation.InvoiceSubscription
{
    public static class InvoiceSubscriptionValidation
    {
        public static Result ValidateAddInvoiceSubscription(InvoiceSubscriptionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.InvoiceSubscriptionDataRequired);

            if (dto.InvoiceID <= 0)
                return Result.Fail(Messages.InvalidInvoiceID);

            if (dto.SubscriptionPlanID <= 0)
                return Result.Fail(Messages.InvalidSubscriptionID);

            if (dto.Quantity <= 0)
                return Result.Fail(Messages.InvoiceItemQuantityInvalid);

            if (dto.UnitPrice < 0)
                return Result.Fail(Messages.ProductPriceInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateInvoiceSubscription(InvoiceSubscriptionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.InvoiceSubscriptionDataRequired);

            if (dto.InvoiceSubscriptionID <= 0)
                return Result.Fail(Messages.InvalidInvoiceSubscriptionID);

            if (dto.InvoiceID <= 0)
                return Result.Fail(Messages.InvalidInvoiceID);

            if (dto.SubscriptionPlanID <= 0)
                return Result.Fail(Messages.InvalidSubscriptionID);

            if (dto.Quantity <= 0)
                return Result.Fail(Messages.InvoiceItemQuantityInvalid);

            if (dto.UnitPrice < 0)
                return Result.Fail(Messages.ProductPriceInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateInvoiceSubscriptionAsync(InvoiceSubscriptionDTO dto)
        {
            var basicValidation = ValidateUpdateInvoiceSubscription(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await InvoiceSubscriptionData.Exists(dto.InvoiceSubscriptionID))
                return Result.Fail(Messages.InvoiceSubscriptionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteInvoiceSubscriptionAsync(int invoiceSubscriptionId)
        {
            if (invoiceSubscriptionId <= 0)
                return Result.Fail(Messages.InvalidInvoiceSubscriptionID);

            if (!await InvoiceSubscriptionData.Exists(invoiceSubscriptionId))
                return Result.Fail(Messages.InvoiceSubscriptionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetInvoiceSubscriptionAsync(int invoiceSubscriptionId)
        {
            if (invoiceSubscriptionId <= 0)
                return Result.Fail(Messages.InvalidInvoiceSubscriptionID);

            if (!await InvoiceSubscriptionData.Exists(invoiceSubscriptionId))
                return Result.Fail(Messages.InvoiceSubscriptionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
