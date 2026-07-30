using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.SubscriptionPlan;
using GMS.DataAccess.EntityData.SubscriptionPlan;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class SubscriptionPlan
    {
        public enMode Mode = enMode.AddNew;

        public int SubscriptionPlanID { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public int DurationDays { get; set; }
        public int NumberOfSessions { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }

        public SubscriptionPlanDTO SPDTO
        {
            get { return new SubscriptionPlanDTO(SubscriptionPlanID, PlanName, DurationDays, NumberOfSessions, Price, Description); }
        }

        private readonly SubscriptionPlanDTO? _OldSubscriptionPlanDTO;

        public SubscriptionPlan(SubscriptionPlanDTO dto, enMode cMode = enMode.AddNew)
        {
            SubscriptionPlanID = dto.SubscriptionPlanID;
            PlanName = dto.PlanName;
            DurationDays = dto.DurationDays;
            NumberOfSessions = dto.NumberOfSessions;
            Price = dto.Price;
            Description = dto.Description;

            if (cMode == enMode.Update)
            {
                _OldSubscriptionPlanDTO = new SubscriptionPlanDTO(dto.SubscriptionPlanID, dto.PlanName, dto.DurationDays,
                    dto.NumberOfSessions, dto.Price, dto.Description);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewSubscriptionPlan()
        {
            try
            {
                SubscriptionPlanID = await SubscriptionPlanData.AddNewSubscriptionPlan(SPDTO);

                if (SubscriptionPlanID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.SubscriptionPlanAdded, SubscriptionPlanID);
        }

        private async Task<Result> _UpdateSubscriptionPlan()
        {
            try
            {
                bool updated = await SubscriptionPlanData.UpdateSubscriptionPlan(SPDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.SubscriptionPlanUpdated);
        }

        public static async Task<List<SubscriptionPlanDTO>> GetAllSubscriptionPlans()
        {
            return await SubscriptionPlanData.GetAllSubscriptionPlans();
        }

        public static async Task<List<SubscriptionPlanDTO>> Search(string value)
        {
            return await SubscriptionPlanData.Search(value);
        }

        public static async Task<SubscriptionPlan?> Find(int subscriptionPlanId)
        {
            var dto = await SubscriptionPlanData.GetSubscriptionPlanById(subscriptionPlanId);

            if (dto != null)
                return new SubscriptionPlan(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:

                    result = await _AddNewSubscriptionPlan();

                    if (result.Success)
                        Mode = enMode.Update;

                    return result;

                case enMode.Update:

                    result = await _UpdateSubscriptionPlan();

                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int subscriptionPlanId)
        {
            try
            {
                bool deleted = await SubscriptionPlanData.DeleteSubscriptionPlan(subscriptionPlanId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.SubscriptionPlanDeleted);
        }

        public static async Task<bool> Exists(int subscriptionPlanId)
        {
            return await SubscriptionPlanData.Exists(subscriptionPlanId);
        }

        public static async Task<(List<SubscriptionPlanDTO> Items, int TotalCount)> GetSubscriptionPlansPage(int pageNumber, int pageSize)
        {
            return await SubscriptionPlanData.GetSubscriptionPlansPage(pageNumber, pageSize);
        }
    }
}
