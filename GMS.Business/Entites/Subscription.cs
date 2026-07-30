using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Subscription;
using GMS.DataAccess.EntityData.Subscription;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class Subscription
    {
        public enMode Mode = enMode.AddNew;

        public int SubscriptionID { get; set; }
        public int MemberID { get; set; }
        public int SubscriptionPlanID { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public int RemainingSessions { get; set; }
        public SubscriptionStatus Status { get; set; }

        public SubscriptionDTO SDTO
        {
            get { return new SubscriptionDTO(SubscriptionID, MemberID, SubscriptionPlanID, StartDate, EndDate, RemainingSessions, Status); }
        }

        private readonly SubscriptionDTO? _OldSubscriptionDTO;
        private readonly CreateSubscriptionDTO? _CreateSubscriptionDTO;

        public Subscription(SubscriptionDTO dto, enMode cMode = enMode.AddNew)
        {
            SubscriptionID = dto.SubscriptionID;
            MemberID = dto.MemberID;
            SubscriptionPlanID = dto.SubscriptionPlanID;
            StartDate = dto.StartDate;
            EndDate = dto.EndDate;
            RemainingSessions = dto.RemainingSessions;
            Status = dto.Status;

            if (cMode == enMode.Update)
            {
                _OldSubscriptionDTO = new SubscriptionDTO(dto.SubscriptionID, dto.MemberID, dto.SubscriptionPlanID,
                    dto.StartDate, dto.EndDate, dto.RemainingSessions, dto.Status);
            }

            Mode = cMode;
        }

        public Subscription(CreateSubscriptionDTO dto)
        {
            _CreateSubscriptionDTO = dto;
            MemberID = dto.MemberID;
            SubscriptionPlanID = dto.SubscriptionPlanID;
            StartDate = dto.StartDate;
            EndDate = dto.EndDate;
            RemainingSessions = dto.RemainingSessions;
            Status = dto.Status;
            Mode = enMode.AddNew;
        }

        private async Task<Result> 
            _AddNewSubscription()
        {
            try
            {
                if (_CreateSubscriptionDTO != null)
                {
                    using var context = new GymDbContext();
                    using var transaction = await context.Database.BeginTransactionAsync();
                    try
                    {
                        var dbSubscription = new DataAccess.Database.Subscription
                        {
                            MemberID = _CreateSubscriptionDTO.MemberID,
                            SubscriptionPlanID = _CreateSubscriptionDTO.SubscriptionPlanID,
                            StartDate = _CreateSubscriptionDTO.StartDate,
                            EndDate = _CreateSubscriptionDTO.EndDate,
                            RemainingSessions = _CreateSubscriptionDTO.RemainingSessions,
                            Status = _CreateSubscriptionDTO.Status
                        };

                        await context.Subscriptions.AddAsync(dbSubscription);
                        await context.SaveChangesAsync();

                        var dbInvoice = new DataAccess.Database.Invoice
                        {
                            PersonID = _CreateSubscriptionDTO.PersonID,
                            CreatedByUserID = _CreateSubscriptionDTO.CreatedByUserID,
                            InvoiceDate = _CreateSubscriptionDTO.InvoiceDate,
                            TotalAmount = _CreateSubscriptionDTO.TotalAmount,
                            DiscountAmount = _CreateSubscriptionDTO.DiscountAmount
                        };

                        await context.Invoices.AddAsync(dbInvoice);
                        await context.SaveChangesAsync();

                        var dbInvoiceSubscription = new DataAccess.Database.InvoiceSubscription
                        {
                            InvoiceID = dbInvoice.InvoiceID,
                            SubscriptionPlanID = _CreateSubscriptionDTO.SubscriptionPlanID,
                            Quantity = _CreateSubscriptionDTO.Quantity,
                            UnitPrice = _CreateSubscriptionDTO.UnitPrice
                        };

                        await context.InvoiceSubscriptions.AddAsync(dbInvoiceSubscription);
                        await context.SaveChangesAsync();

                        await transaction.CommitAsync();

                        SubscriptionID = dbSubscription.SubscriptionID;
                        MemberID = dbSubscription.MemberID;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        return Result.Fail(Messages.ExceptionError);
                    }
                }
                else
                {
                    SubscriptionID = await SubscriptionData.AddNewSubscription(SDTO);

                    if (SubscriptionID <= 0)
                        return Result.Fail(Messages.OperationFailed);
                }
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.SubscriptionAdded, SubscriptionID);
        }

        private async Task<Result> _UpdateSubscription()
        {
            try
            {
                bool updated = await SubscriptionData.UpdateSubscription(SDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.SubscriptionUpdated);
        }

        public static async Task<List<SubscriptionDTO>> GetAllSubscriptions()
        {
            return await SubscriptionData.GetAllSubscriptions();
        }

        public static async Task<Subscription?> Find(int subscriptionId)
        {
            var dto = await SubscriptionData.GetSubscriptionById(subscriptionId);

            if (dto != null)
                return new Subscription(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewSubscription();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateSubscription();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int subscriptionId)
        {
            try
            {
                bool deleted = await SubscriptionData.DeleteSubscription(subscriptionId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.SubscriptionDeleted);
        }

        public static async Task<bool> Exists(int subscriptionId)
        {
            return await SubscriptionData.Exists(subscriptionId);
        }

        public static async Task<(List<SubscriptionDTO> Items, int TotalCount)> GetSubscriptionsPage(int pageNumber, int pageSize)
        {
            return await SubscriptionData.GetSubscriptionsPage(pageNumber, pageSize);
        }
    }
}
