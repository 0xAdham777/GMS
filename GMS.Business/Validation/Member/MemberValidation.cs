using GMS.Business.Common;
using GMS.DataAccess.DTOs.Member;
using GMS.DataAccess.EntityData.Member;
using GMS.DataAccess.EntityData.Person;
using GMS.DataAccess.EntityData.SubscriptionPlan;
using GMS.DataAccess.EntityData.User;

namespace GMS.Business.Validation.Member
{
    public static class MemberValidation
    {
        public static Result ValidateAddMember(MemberDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.MemberDataRequired);

            if (dto.PersonID <= 0)
                return Result.Fail(Messages.InvalidMemberID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddMemberAsync(MemberDTO dto)
        {
            var basicValidation = ValidateAddMember(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await MemberData.IsValidPerson(dto.PersonID))
                return Result.Fail(Messages.InvalidMemberID);

            if (await MemberData.ExistsByPersonId(dto.PersonID))
                return Result.Fail(Messages.MemberAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.RFIDTagCode) && await MemberData.ExistsByRFIDTagCode(dto.RFIDTagCode))
                return Result.Fail(Messages.RFIDTagAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateCreateMember(CreateMemberDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.MemberDataRequired);

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                return Result.Fail(Messages.FirstNameRequired);

            if (string.IsNullOrWhiteSpace(dto.LastName))
                return Result.Fail(Messages.LastNameRequired);

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
                return Result.Fail(Messages.PhoneNumberRequired);

            if (dto.SubscriptionPlanID <= 0)
                return Result.Fail(Messages.InvalidSubscriptionPlanID);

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

            if (dto.PaymentAmount <= 0)
                return Result.Fail(Messages.PaymentAmountInvalid);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateCreateMemberAsync(CreateMemberDTO dto)
        {
            var basicValidation = ValidateCreateMember(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (await PersonData.ExistsByPhoneNumber(dto.PhoneNumber))
                return Result.Fail(Messages.PhoneNumberAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.Email) && await PersonData.ExistsByEmail(dto.Email))
                return Result.Fail(Messages.EmailAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.NationalID) && await PersonData.ExistsByNationalID(dto.NationalID))
                return Result.Fail(Messages.NationalIDAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.RFIDTagCode) && await MemberData.ExistsByRFIDTagCode(dto.RFIDTagCode))
                return Result.Fail(Messages.RFIDTagAlreadyExists);

            if (!await SubscriptionPlanData.Exists(dto.SubscriptionPlanID))
                return Result.Fail(Messages.InvalidSubscriptionPlanID);

            if (!await UserData.Exists(dto.CreatedByUserID))
                return Result.Fail(Messages.InvalidUserID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateMember(MemberDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.MemberDataRequired);

            if (dto.MemberID <= 0)
                return Result.Fail(Messages.InvalidMemberID);

            if (dto.PersonID <= 0)
                return Result.Fail(Messages.InvalidMemberID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateMemberAsync(MemberDTO dto)
        {
            var basicValidation = ValidateUpdateMember(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await MemberData.Exists(dto.MemberID))
                return Result.Fail(Messages.MemberNotFound);

            if (!await MemberData.IsValidPerson(dto.PersonID))
                return Result.Fail(Messages.InvalidMemberID);

            if (await MemberData.ExistsByPersonIdExcept(dto.PersonID, dto.MemberID))
                return Result.Fail(Messages.MemberAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.RFIDTagCode) && await MemberData.ExistsByRFIDTagCodeExcept(dto.RFIDTagCode, dto.MemberID))
                return Result.Fail(Messages.RFIDTagAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteMemberAsync(int memberId)
        {
            if (memberId <= 0)
                return Result.Fail(Messages.InvalidMemberID);

            if (!await MemberData.Exists(memberId))
                return Result.Fail(Messages.MemberNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetMemberAsync(int memberId)
        {
            if (memberId <= 0)
                return Result.Fail(Messages.InvalidMemberID);

            if (!await MemberData.Exists(memberId))
                return Result.Fail(Messages.MemberNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateCanAccessAsync(int memberId)
        {
            if (memberId <= 0)
                return Result.Fail(Messages.InvalidMemberID);

            if (!await MemberData.Exists(memberId))
                return Result.Fail(Messages.MemberNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
