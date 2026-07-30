using GMS.Business.Common;
using GMS.DataAccess.DTOs.Invoice;
using GMS.DataAccess.EntityData.Invoice;
using GMS.DataAccess.EntityData.Person;
using GMS.DataAccess.EntityData.Product;
using GMS.DataAccess.EntityData.SubscriptionPlan;
using GMS.DataAccess.EntityData.User;

namespace GMS.Business.Validation.Invoice
{
    public static class InvoiceValidation
    {
        public static Result ValidateAddInvoice(InvoiceDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.InvoiceDataRequired);

            if (dto.CreatedByUserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (dto.TotalAmount < 0)
                return Result.Fail(Messages.InvoiceAmountInvalid);

            if (dto.DiscountAmount < 0 || dto.DiscountAmount > dto.TotalAmount)
                return Result.Fail(Messages.InvoiceDiscountInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateCreateInvoiceWithSubscription(CreateInvoiceWithSubscriptionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.InvoiceDataRequired);

            if (dto.CreatedByUserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (dto.TotalAmount < 0)
                return Result.Fail(Messages.InvoiceAmountInvalid);

            if (dto.DiscountAmount < 0 || dto.DiscountAmount > dto.TotalAmount)
                return Result.Fail(Messages.InvoiceDiscountInvalid);

            if (dto.SubscriptionPlanID <= 0)
                return Result.Fail(Messages.InvalidSubscriptionPlanID);

            if (dto.Quantity <= 0)
                return Result.Fail(Messages.InvoiceItemQuantityInvalid);

            if (dto.UnitPrice < 0)
                return Result.Fail(Messages.PlanPriceInvalid);

            if (dto.PaymentAmount <= 0)
                return Result.Fail(Messages.PaymentAmountInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateCreateInvoiceWithSubscriptionAsync(CreateInvoiceWithSubscriptionDTO dto)
        {
            var basicValidation = ValidateCreateInvoiceWithSubscription(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await UserData.Exists(dto.CreatedByUserID))
                return Result.Fail(Messages.InvalidUserID);

            if (!await SubscriptionPlanData.Exists(dto.SubscriptionPlanID))
                return Result.Fail(Messages.SubscriptionPlanNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateCreateInvoiceWithItem(CreateInvoiceWithItemDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.InvoiceDataRequired);

            if (dto.CreatedByUserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (dto.TotalAmount < 0)
                return Result.Fail(Messages.InvoiceAmountInvalid);

            if (dto.DiscountAmount < 0 || dto.DiscountAmount > dto.TotalAmount)
                return Result.Fail(Messages.InvoiceDiscountInvalid);

            if (dto.ProductID <= 0)
                return Result.Fail(Messages.InvalidProductID);

            if (dto.Quantity <= 0)
                return Result.Fail(Messages.InvoiceItemQuantityInvalid);

            if (dto.UnitPrice < 0)
                return Result.Fail(Messages.ProductPriceInvalid);

            if (dto.PaymentAmount <= 0)
                return Result.Fail(Messages.PaymentAmountInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateCreateInvoiceWithItemAsync(CreateInvoiceWithItemDTO dto)
        {
            var basicValidation = ValidateCreateInvoiceWithItem(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await UserData.Exists(dto.CreatedByUserID))
                return Result.Fail(Messages.InvalidUserID);

            if (!await ProductData.Exists(dto.ProductID))
                return Result.Fail(Messages.InvalidProductID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateInvoice(InvoiceDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.InvoiceDataRequired);

            if (dto.InvoiceID <= 0)
                return Result.Fail(Messages.InvalidInvoiceID);

            if (dto.CreatedByUserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (dto.TotalAmount < 0)
                return Result.Fail(Messages.InvoiceAmountInvalid);

            if (dto.DiscountAmount < 0 || dto.DiscountAmount > dto.TotalAmount)
                return Result.Fail(Messages.InvoiceDiscountInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateInvoiceAsync(InvoiceDTO dto)
        {
            var basicValidation = ValidateUpdateInvoice(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await InvoiceData.Exists(dto.InvoiceID))
                return Result.Fail(Messages.InvoiceNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteInvoiceAsync(int invoiceId)
        {
            if (invoiceId <= 0)
                return Result.Fail(Messages.InvalidInvoiceID);

            if (!await InvoiceData.Exists(invoiceId))
                return Result.Fail(Messages.InvoiceNotFound);

            if (await InvoiceData.HasInvoiceItems(invoiceId) ||
                await InvoiceData.HasInvoiceSubscriptions(invoiceId) ||
                await InvoiceData.HasPayments(invoiceId))
                return Result.Fail(Messages.InvoiceStillReferenced);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetInvoiceAsync(int invoiceId)
        {
            if (invoiceId <= 0)
                return Result.Fail(Messages.InvalidInvoiceID);

            if (!await InvoiceData.Exists(invoiceId))
                return Result.Fail(Messages.InvoiceNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAllDebtsAsync(int personId)
        {
            if (personId <= 0)
                return Result.Fail(Messages.InvalidPersonID);

            if (!await PersonData.Exists(personId))
                return Result.Fail(Messages.PersonNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
