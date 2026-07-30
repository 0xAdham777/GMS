using GMS.Business.Common;
using GMS.DataAccess.DTOs.EmployeeRole;
using GMS.DataAccess.EntityData.EmployeeRole;

namespace GMS.Business.Validation.EmployeeRole
{
    public static class EmployeeRoleValidation
    {
        public static Result ValidateAddEmployeeRole(EmployeeRoleDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.EmployeeRoleDataRequired);

            if (string.IsNullOrWhiteSpace(dto.RoleName))
                return Result.Fail(Messages.EmployeeRoleNameRequired);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddEmployeeRoleAsync(EmployeeRoleDTO dto)
        {
            var basicValidation = ValidateAddEmployeeRole(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (await EmployeeRoleData.ExistsByName(dto.RoleName))
                return Result.Fail(Messages.EmployeeRoleNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateEmployeeRole(EmployeeRoleDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.EmployeeRoleDataRequired);

            if (dto.EmployeeRoleID <= 0)
                return Result.Fail(Messages.InvalidEmployeeRoleID);

            if (string.IsNullOrWhiteSpace(dto.RoleName))
                return Result.Fail(Messages.EmployeeRoleNameRequired);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateEmployeeRoleAsync(EmployeeRoleDTO dto)
        {
            var basicValidation = ValidateUpdateEmployeeRole(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await EmployeeRoleData.Exists(dto.EmployeeRoleID))
                return Result.Fail(Messages.EmployeeRoleNotFound);

            if (await EmployeeRoleData.ExistsByNameExcept(dto.RoleName, dto.EmployeeRoleID))
                return Result.Fail(Messages.EmployeeRoleNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteEmployeeRoleAsync(int employeeRoleId)
        {
            if (employeeRoleId <= 0)
                return Result.Fail(Messages.InvalidEmployeeRoleID);

            if (!await EmployeeRoleData.Exists(employeeRoleId))
                return Result.Fail(Messages.EmployeeRoleNotFound);

            if (await EmployeeRoleData.IsReferencedByEmployees(employeeRoleId))
                return Result.Fail(Messages.EmployeeRoleStillReferenced);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetEmployeeRoleAsync(int employeeRoleId)
        {
            if (employeeRoleId <= 0)
                return Result.Fail(Messages.InvalidEmployeeRoleID);

            if (!await EmployeeRoleData.Exists(employeeRoleId))
                return Result.Fail(Messages.EmployeeRoleNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
