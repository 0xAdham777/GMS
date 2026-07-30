using GMS.Business.Common;
using GMS.DataAccess.DTOs.Coach;
using GMS.DataAccess.EntityData.Coach;
using GMS.DataAccess.EntityData.Employee;
using GMS.DataAccess.EntityData.Person;

namespace GMS.Business.Validation.Coach
{
    public static class CoachValidation
    {
        public static Result ValidateAddCoach(CoachDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.CoachDataRequired);

            if (dto.EmployeeID <= 0)
                return Result.Fail(Messages.InvalidEmployeeID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddCoachAsync(CoachDTO dto)
        {
            var basicValidation = ValidateAddCoach(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await CoachData.IsValidEmployee(dto.EmployeeID))
                return Result.Fail(Messages.EmployeeNotFound);

            if (await CoachData.ExistsByEmployeeId(dto.EmployeeID))
                return Result.Fail(Messages.CoachAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateCreateCoach(CreateCoachDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.CoachDataRequired);

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                return Result.Fail(Messages.FirstNameRequired);

            if (string.IsNullOrWhiteSpace(dto.LastName))
                return Result.Fail(Messages.LastNameRequired);

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
                return Result.Fail(Messages.PhoneNumberRequired);

            if (dto.EmployeeRoleID <= 0)
                return Result.Fail(Messages.InvalidEmployeeRoleID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateCreateCoachAsync(CreateCoachDTO dto)
        {
            var basicValidation = ValidateCreateCoach(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (await PersonData.ExistsByPhoneNumber(dto.PhoneNumber))
                return Result.Fail(Messages.PhoneNumberAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.Email) && await PersonData.ExistsByEmail(dto.Email))
                return Result.Fail(Messages.EmailAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.NationalID) && await PersonData.ExistsByNationalID(dto.NationalID))
                return Result.Fail(Messages.NationalIDAlreadyExists);

            if (!await EmployeeData.IsValidEmployeeRole(dto.EmployeeRoleID))
                return Result.Fail(Messages.InvalidEmployeeRoleID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateCoach(CoachDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.CoachDataRequired);

            if (dto.CoachID <= 0)
                return Result.Fail(Messages.InvalidCoachID);

            if (dto.EmployeeID <= 0)
                return Result.Fail(Messages.InvalidEmployeeID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateCoachAsync(CoachDTO dto)
        {
            var basicValidation = ValidateUpdateCoach(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await CoachData.Exists(dto.CoachID))
                return Result.Fail(Messages.CoachNotFound);

            if (!await CoachData.IsValidEmployee(dto.EmployeeID))
                return Result.Fail(Messages.EmployeeNotFound);

            if (await CoachData.ExistsByEmployeeIdExcept(dto.EmployeeID, dto.CoachID))
                return Result.Fail(Messages.CoachAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteCoachAsync(int coachId)
        {
            if (coachId <= 0)
                return Result.Fail(Messages.InvalidCoachID);

            if (!await CoachData.Exists(coachId))
                return Result.Fail(Messages.CoachNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetCoachAsync(int coachId)
        {
            if (coachId <= 0)
                return Result.Fail(Messages.InvalidCoachID);

            if (!await CoachData.Exists(coachId))
                return Result.Fail(Messages.CoachNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
