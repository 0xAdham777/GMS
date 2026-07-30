using GMS.Business.Common;
using GMS.DataAccess.DTOs.InvoiceSubscription;
using GMS.DataAccess.EntityData.InvoiceSubscription;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class InvoiceSubscription
    {
        public enMode Mode = enMode.AddNew;

        public int InvoiceSubscriptionID { get; set; }
        public int InvoiceID { get; set; }
        public int SubscriptionPlanID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public InvoiceSubscriptionDTO ISDTO
        {
            get { return new InvoiceSubscriptionDTO(InvoiceSubscriptionID, InvoiceID, SubscriptionPlanID, Quantity, UnitPrice); }
        }

        private readonly InvoiceSubscriptionDTO? _OldInvoiceSubscriptionDTO;

        public InvoiceSubscription(InvoiceSubscriptionDTO dto, enMode cMode = enMode.AddNew)
        {
            InvoiceSubscriptionID = dto.InvoiceSubscriptionID;
            InvoiceID = dto.InvoiceID;
            SubscriptionPlanID = dto.SubscriptionPlanID;
            Quantity = dto.Quantity;
            UnitPrice = dto.UnitPrice;

            if (cMode == enMode.Update)
            {
                _OldInvoiceSubscriptionDTO = new InvoiceSubscriptionDTO(dto.InvoiceSubscriptionID, dto.InvoiceID,
                    dto.SubscriptionPlanID, dto.Quantity, dto.UnitPrice);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewInvoiceSubscription()
        {
            try
            {
                InvoiceSubscriptionID = await InvoiceSubscriptionData.AddNewInvoiceSubscription(ISDTO);

                if (InvoiceSubscriptionID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.InvoiceSubscriptionAdded, InvoiceSubscriptionID);
        }

        private async Task<Result> _UpdateInvoiceSubscription()
        {
            try
            {
                bool updated = await InvoiceSubscriptionData.UpdateInvoiceSubscription(ISDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.InvoiceSubscriptionUpdated);
        }

        public static async Task<List<InvoiceSubscriptionDTO>> GetAllInvoiceSubscriptions()
        {
            return await InvoiceSubscriptionData.GetAllInvoiceSubscriptions();
        }

        public static async Task<List<InvoiceSubscriptionDTO>> GetByInvoiceId(int invoiceId)
        {
            return await InvoiceSubscriptionData.GetByInvoiceId(invoiceId);
        }

        public static async Task<InvoiceSubscription?> Find(int invoiceSubscriptionId)
        {
            var dto = await InvoiceSubscriptionData.GetInvoiceSubscriptionById(invoiceSubscriptionId);

            if (dto != null)
                return new InvoiceSubscription(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewInvoiceSubscription();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateInvoiceSubscription();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int invoiceSubscriptionId)
        {
            try
            {
                bool deleted = await InvoiceSubscriptionData.DeleteInvoiceSubscription(invoiceSubscriptionId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.InvoiceSubscriptionDeleted);
        }

        public static async Task<bool> Exists(int invoiceSubscriptionId)
        {
            return await InvoiceSubscriptionData.Exists(invoiceSubscriptionId);
        }

        public static async Task<(List<InvoiceSubscriptionDTO> Items, int TotalCount)> GetInvoiceSubscriptionsPage(int pageNumber, int pageSize)
        {
            return await InvoiceSubscriptionData.GetInvoiceSubscriptionsPage(pageNumber, pageSize);
        }
    }
}
