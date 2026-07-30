using GMS.Business.Common;
using GMS.DataAccess.DTOs.Employee;
using GMS.DataAccess.EntityData.Employee;
using GMS.DataAccess.EntityData.User;

namespace GMS.Business.Validation.Employee
{
    public static class EmployeeValidation
    {
        public static Result ValidateAddEmployee(EmployeeDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.EmployeeDataRequired);

            if (dto.PersonID <= 0)
                return Result.Fail(Messages.InvalidPersonID);

            if (dto.EmployeeRoleID <= 0)
                return Result.Fail(Messages.InvalidEmployeeRoleID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddEmployeeAsync(EmployeeDTO dto)
        {
            var basicValidation = ValidateAddEmployee(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await EmployeeData.IsValidPerson(dto.PersonID))
                return Result.Fail(Messages.PersonNotFound);

            if (await EmployeeData.ExistsByPersonId(dto.PersonID))
                return Result.Fail(Messages.EmployeeAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateCreateEmployee(CreateEmployeeDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.EmployeeDataRequired);

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                return Result.Fail(Messages.FirstNameRequired);

            if (string.IsNullOrWhiteSpace(dto.LastName))
                return Result.Fail(Messages.LastNameRequired);

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
                return Result.Fail(Messages.PhoneNumberRequired);

            if (dto.EmployeeRoleID <= 0)
                return Result.Fail(Messages.InvalidEmployeeRoleID);

            if (dto.Salary <= 0)
                return Result.Fail(Messages.SalaryMustBePositive);

            if (dto.CreatedByUserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateCreateEmployeeAsync(CreateEmployeeDTO dto)
        {
            var basicValidation = ValidateCreateEmployee(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (await EmployeeData.ExistsByPhoneNumber(dto.PhoneNumber))
                return Result.Fail(Messages.PhoneNumberAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.Email) && await EmployeeData.ExistsByEmail(dto.Email))
                return Result.Fail(Messages.EmailAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.NationalID) && await EmployeeData.ExistsByNationalID(dto.NationalID))
                return Result.Fail(Messages.NationalIDAlreadyExists);

            if (!await EmployeeData.IsValidEmployeeRole(dto.EmployeeRoleID))
                return Result.Fail(Messages.InvalidEmployeeRoleID);

            if (!await UserData.Exists(dto.CreatedByUserID))
                return Result.Fail(Messages.InvalidUserID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateEmployee(EmployeeDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.EmployeeDataRequired);

            if (dto.EmployeeID <= 0)
                return Result.Fail(Messages.InvalidEmployeeID);

            if (dto.PersonID <= 0)
                return Result.Fail(Messages.InvalidPersonID);

            if (dto.EmployeeRoleID <= 0)
                return Result.Fail(Messages.InvalidEmployeeRoleID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateEmployeeAsync(EmployeeDTO dto)
        {
            var basicValidation = ValidateUpdateEmployee(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await EmployeeData.Exists(dto.EmployeeID))
                return Result.Fail(Messages.EmployeeNotFound);

            if (!await EmployeeData.IsValidPerson(dto.PersonID))
                return Result.Fail(Messages.PersonNotFound);

            if (await EmployeeData.ExistsByPersonIdExcept(dto.PersonID, dto.EmployeeID))
                return Result.Fail(Messages.EmployeeAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteEmployeeAsync(int employeeId)
        {
            if (employeeId <= 0)
                return Result.Fail(Messages.InvalidEmployeeID);

            if (!await EmployeeData.Exists(employeeId))
                return Result.Fail(Messages.EmployeeNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetEmployeeAsync(int employeeId)
        {
            if (employeeId <= 0)
                return Result.Fail(Messages.InvalidEmployeeID);

            if (!await EmployeeData.Exists(employeeId))
                return Result.Fail(Messages.EmployeeNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
