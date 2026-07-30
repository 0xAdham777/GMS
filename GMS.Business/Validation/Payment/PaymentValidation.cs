using GMS.Business.Common;
using GMS.DataAccess.DTOs.Payment;
using GMS.DataAccess.EntityData.Invoice;
using GMS.DataAccess.EntityData.Payment;

namespace GMS.Business.Validation.Payment
{
    public static class PaymentValidation
    {
        public static Result ValidateAddPayment(PaymentDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.PaymentDataRequired);

            if (dto.InvoiceID <= 0)
                return Result.Fail(Messages.InvalidInvoiceID);

            if (dto.PaymentAmount <= 0)
                return Result.Fail(Messages.PaymentAmountInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddPaymentAsync(PaymentDTO dto)
        {
            var basicValidation = ValidateAddPayment(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await InvoiceData.Exists(dto.InvoiceID))
                return Result.Fail(Messages.InvoiceNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdatePayment(PaymentDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.PaymentDataRequired);

            if (dto.PaymentID <= 0)
                return Result.Fail(Messages.InvalidPaymentID);

            if (dto.InvoiceID <= 0)
                return Result.Fail(Messages.InvalidInvoiceID);

            if (dto.PaymentAmount <= 0)
                return Result.Fail(Messages.PaymentAmountInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdatePaymentAsync(PaymentDTO dto)
        {
            var basicValidation = ValidateUpdatePayment(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await PaymentData.Exists(dto.PaymentID))
                return Result.Fail(Messages.PaymentNotFound);

            if (!await InvoiceData.Exists(dto.InvoiceID))
                return Result.Fail(Messages.InvoiceNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeletePaymentAsync(int paymentId)
        {
            if (paymentId <= 0)
                return Result.Fail(Messages.InvalidPaymentID);

            if (!await PaymentData.Exists(paymentId))
                return Result.Fail(Messages.PaymentNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetPaymentAsync(int paymentId)
        {
            if (paymentId <= 0)
                return Result.Fail(Messages.InvalidPaymentID);

            if (!await PaymentData.Exists(paymentId))
                return Result.Fail(Messages.PaymentNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
