using GMS.Business.Common;
using GMS.DataAccess.DTOs.SubscriptionPlan;
using GMS.DataAccess.EntityData.SubscriptionPlan;

namespace GMS.Business.Validation.SubscriptionPlan
{
    public static class SubscriptionPlanValidation
    {
        public static Result ValidateAddSubscriptionPlan(SubscriptionPlanDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.SubscriptionPlanDataRequired);

            if (string.IsNullOrWhiteSpace(dto.PlanName))
                return Result.Fail(Messages.PlanNameRequired);

            if (dto.DurationDays <= 0)
                return Result.Fail(Messages.PlanDurationInvalid);

            if (dto.NumberOfSessions <= 0 || dto.NumberOfSessions > dto.DurationDays)
                return Result.Fail(Messages.PlanSessionsInvalid);

            if (dto.Price < 0)
                return Result.Fail(Messages.PlanPriceInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddSubscriptionPlanAsync(SubscriptionPlanDTO dto)
        {
            var basicValidation = ValidateAddSubscriptionPlan(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (await SubscriptionPlanData.ExistsByPlanName(dto.PlanName))
                return Result.Fail(Messages.PlanNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateSubscriptionPlan(SubscriptionPlanDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.SubscriptionPlanDataRequired);

            if (dto.SubscriptionPlanID <= 0)
                return Result.Fail(Messages.InvalidSubscriptionPlanID);

            if (string.IsNullOrWhiteSpace(dto.PlanName))
                return Result.Fail(Messages.PlanNameRequired);

            if (dto.DurationDays <= 0)
                return Result.Fail(Messages.PlanDurationInvalid);

            if (dto.NumberOfSessions <= 0 || dto.NumberOfSessions > dto.DurationDays)
                return Result.Fail(Messages.PlanSessionsInvalid);

            if (dto.Price < 0)
                return Result.Fail(Messages.PlanPriceInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateSubscriptionPlanAsync(SubscriptionPlanDTO dto)
        {
            var basicValidation = ValidateUpdateSubscriptionPlan(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await SubscriptionPlanData.Exists(dto.SubscriptionPlanID))
                return Result.Fail(Messages.SubscriptionPlanNotFound);

            if (await SubscriptionPlanData.ExistsByPlanNameExcept(dto.PlanName, dto.SubscriptionPlanID))
                return Result.Fail(Messages.PlanNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteSubscriptionPlanAsync(int subscriptionPlanId)
        {
            if (subscriptionPlanId <= 0)
                return Result.Fail(Messages.InvalidSubscriptionPlanID);

            if (!await SubscriptionPlanData.Exists(subscriptionPlanId))
                return Result.Fail(Messages.SubscriptionPlanNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetSubscriptionPlanAsync(int subscriptionPlanId)
        {
            if (subscriptionPlanId <= 0)
                return Result.Fail(Messages.InvalidSubscriptionPlanID);

            if (!await SubscriptionPlanData.Exists(subscriptionPlanId))
                return Result.Fail(Messages.SubscriptionPlanNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
