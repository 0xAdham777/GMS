using GMS.Business.Common;
using GMS.DataAccess.DTOs.EmployeeSalary;
using GMS.DataAccess.EntityData.EmployeeSalary;

namespace GMS.Business.Validation.EmployeeSalary
{
    public static class EmployeeSalaryValidation
    {
        public static Result ValidateAddEmployeeSalary(EmployeeSalaryDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.EmployeeSalaryDataRequired);

            if (dto.EmployeeID <= 0)
                return Result.Fail(Messages.InvalidEmployeeID);

            if (dto.Salary <= 0)
                return Result.Fail(Messages.SalaryMustBePositive);

            if (dto.CreatedByUserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (dto.EndDate.HasValue && dto.EndDate.Value <= dto.StartDate)
                return Result.Fail(Messages.EmployeeSalaryInvalidRange);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddEmployeeSalaryAsync(EmployeeSalaryDTO dto)
        {
            var basicValidation = ValidateAddEmployeeSalary(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await EmployeeSalaryData.IsValidEmployee(dto.EmployeeID))
                return Result.Fail(Messages.EmployeeNotFound);

            if (!await EmployeeSalaryData.IsValidUser(dto.CreatedByUserID))
                return Result.Fail(Messages.UserNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateEmployeeSalary(EmployeeSalaryDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.EmployeeSalaryDataRequired);

            if (dto.EmployeeSalaryID <= 0)
                return Result.Fail(Messages.InvalidEmployeeSalaryID);

            if (dto.EmployeeID <= 0)
                return Result.Fail(Messages.InvalidEmployeeID);

            if (dto.Salary <= 0)
                return Result.Fail(Messages.SalaryMustBePositive);

            if (dto.CreatedByUserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (dto.EndDate.HasValue && dto.EndDate.Value <= dto.StartDate)
                return Result.Fail(Messages.EmployeeSalaryInvalidRange);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateEmployeeSalaryAsync(EmployeeSalaryDTO dto)
        {
            var basicValidation = ValidateUpdateEmployeeSalary(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await EmployeeSalaryData.Exists(dto.EmployeeSalaryID))
                return Result.Fail(Messages.EmployeeSalaryNotFound);

            if (!await EmployeeSalaryData.IsValidEmployee(dto.EmployeeID))
                return Result.Fail(Messages.EmployeeNotFound);

            if (!await EmployeeSalaryData.IsValidUser(dto.CreatedByUserID))
                return Result.Fail(Messages.UserNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteEmployeeSalaryAsync(int employeeSalaryId)
        {
            if (employeeSalaryId <= 0)
                return Result.Fail(Messages.InvalidEmployeeSalaryID);

            if (!await EmployeeSalaryData.Exists(employeeSalaryId))
                return Result.Fail(Messages.EmployeeSalaryNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetEmployeeSalaryAsync(int employeeSalaryId)
        {
            if (employeeSalaryId <= 0)
                return Result.Fail(Messages.InvalidEmployeeSalaryID);

            if (!await EmployeeSalaryData.Exists(employeeSalaryId))
                return Result.Fail(Messages.EmployeeSalaryNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
