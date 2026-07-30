using GMS.Business.Common;
using GMS.DataAccess.DTOs.Subscription;
using GMS.DataAccess.EntityData.Member;
using GMS.DataAccess.EntityData.Subscription;
using GMS.DataAccess.EntityData.SubscriptionPlan;
using GMS.DataAccess.EntityData.User;

namespace GMS.Business.Validation.Subscription
{
    public static class SubscriptionValidation
    {
        public static Result ValidateAddSubscription(SubscriptionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.SubscriptionDataRequired);

            if (dto.MemberID <= 0)
                return Result.Fail(Messages.InvalidMemberID);

            if (dto.SubscriptionPlanID <= 0)
                return Result.Fail(Messages.InvalidSubscriptionPlanID);

            if (dto.EndDate <= dto.StartDate)
                return Result.Fail(Messages.SubscriptionDateInvalid);

            if (dto.RemainingSessions < 0)
                return Result.Fail(Messages.SubscriptionRemainingSessionsInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddSubscriptionAsync(SubscriptionDTO dto)
        {
            var basicValidation = ValidateAddSubscription(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await SubscriptionPlanData.Exists(dto.SubscriptionPlanID))
                return Result.Fail(Messages.SubscriptionPlanNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateCreateSubscription(CreateSubscriptionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.SubscriptionDataRequired);

            if (dto.MemberID <= 0)
                return Result.Fail(Messages.InvalidMemberID);

            if (dto.SubscriptionPlanID <= 0)
                return Result.Fail(Messages.InvalidSubscriptionPlanID);

            if (dto.EndDate <= dto.StartDate)
                return Result.Fail(Messages.SubscriptionDateInvalid);

            if (dto.RemainingSessions < 0)
                return Result.Fail(Messages.SubscriptionRemainingSessionsInvalid);

            if (dto.CreatedByUserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (dto.TotalAmount < 0)
                return Result.Fail(Messages.InvoiceAmountInvalid);

            if (dto.DiscountAmount < 0 || dto.DiscountAmount > dto.TotalAmount)
                return Result.Fail(Messages.InvoiceDiscountInvalid);

            if (dto.Quantity <= 0)
                return Result.Fail(Messages.InvoiceItemQuantityInvalid);

            if (dto.UnitPrice < 0)
                return Result.Fail(Messages.PlanPriceInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateCreateSubscriptionAsync(CreateSubscriptionDTO dto)
        {
            var basicValidation = ValidateCreateSubscription(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await MemberData.Exists(dto.MemberID))
                return Result.Fail(Messages.MemberNotFound);

            if (!await SubscriptionPlanData.Exists(dto.SubscriptionPlanID))
                return Result.Fail(Messages.SubscriptionPlanNotFound);

            if (!await UserData.Exists(dto.CreatedByUserID))
                return Result.Fail(Messages.InvalidUserID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateSubscription(SubscriptionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.SubscriptionDataRequired);

            if (dto.SubscriptionID <= 0)
                return Result.Fail(Messages.InvalidSubscriptionID);

            if (dto.MemberID <= 0)
                return Result.Fail(Messages.InvalidMemberID);

            if (dto.SubscriptionPlanID <= 0)
                return Result.Fail(Messages.InvalidSubscriptionPlanID);

            if (dto.EndDate <= dto.StartDate)
                return Result.Fail(Messages.SubscriptionDateInvalid);

            if (dto.RemainingSessions < 0)
                return Result.Fail(Messages.SubscriptionRemainingSessionsInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateSubscriptionAsync(SubscriptionDTO dto)
        {
            var basicValidation = ValidateUpdateSubscription(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await SubscriptionData.Exists(dto.SubscriptionID))
                return Result.Fail(Messages.SubscriptionNotFound);

            if (!await SubscriptionPlanData.Exists(dto.SubscriptionPlanID))
                return Result.Fail(Messages.SubscriptionPlanNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteSubscriptionAsync(int subscriptionId)
        {
            if (subscriptionId <= 0)
                return Result.Fail(Messages.InvalidSubscriptionID);

            if (!await SubscriptionData.Exists(subscriptionId))
                return Result.Fail(Messages.SubscriptionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetSubscriptionAsync(int subscriptionId)
        {
            if (subscriptionId <= 0)
                return Result.Fail(Messages.InvalidSubscriptionID);

            if (!await SubscriptionData.Exists(subscriptionId))
                return Result.Fail(Messages.SubscriptionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
