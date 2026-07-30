using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Payment;
using GMS.DataAccess.EntityData.Payment;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class Payment
    {
        public enMode Mode = enMode.AddNew;

        public int PaymentID { get; set; }
        public int InvoiceID { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }

        public PaymentDTO PDTO
        {
            get { return new PaymentDTO(PaymentID, InvoiceID, PaymentAmount, PaymentDate); }
        }

        private readonly PaymentDTO? _OldPaymentDTO;

        public Payment(PaymentDTO dto, enMode cMode = enMode.AddNew)
        {
            PaymentID = dto.PaymentID;
            InvoiceID = dto.InvoiceID;
            PaymentAmount = dto.PaymentAmount;
            PaymentDate = dto.PaymentDate;

            if (cMode == enMode.Update)
            {
                _OldPaymentDTO = new PaymentDTO(dto.PaymentID, dto.InvoiceID, dto.PaymentAmount, dto.PaymentDate);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewPayment()
        {
            try
            {
                PaymentID = await PaymentData.AddNewPayment(PDTO);

                if (PaymentID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.PaymentAdded, PaymentID);
        }

        private async Task<Result> _UpdatePayment()
        {
            try
            {
                bool updated = await PaymentData.UpdatePayment(PDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.PaymentUpdated);
        }

        public static async Task<List<PaymentDTO>> GetAllPayments()
        {
            return await PaymentData.GetAllPayments();
        }

        public static async Task<List<PaymentDTO>> GetByInvoiceId(int invoiceId)
        {
            return await PaymentData.GetByInvoiceId(invoiceId);
        }

        public static async Task<Payment?> Find(int paymentId)
        {
            var dto = await PaymentData.GetPaymentById(paymentId);

            if (dto != null)
                return new Payment(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewPayment();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdatePayment();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int paymentId)
        {
            try
            {
                bool deleted = await PaymentData.DeletePayment(paymentId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.PaymentDeleted);
        }

        public static async Task<bool> Exists(int paymentId)
        {
            return await PaymentData.Exists(paymentId);
        }

        public static async Task<(List<PaymentDTO> Items, int TotalCount)> GetPaymentsPage(int pageNumber, int pageSize)
        {
            return await PaymentData.GetPaymentsPage(pageNumber, pageSize);
        }
    }
}
