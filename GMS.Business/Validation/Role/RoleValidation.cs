using GMS.Business.Common;
using GMS.DataAccess.DTOs.Role;
using GMS.DataAccess.EntityData.Role;

namespace GMS.Business.Validation.Role
{
    public static class RoleValidation
    {
        public static Result ValidateAddRole(RoleDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.RoleDataRequired);

            if (string.IsNullOrWhiteSpace(dto.RoleName))
                return Result.Fail(Messages.RoleNameRequired);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddRoleAsync(RoleDTO dto)
        {
            var basicValidation = ValidateAddRole(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (await RoleData.ExistsByName(dto.RoleName))
                return Result.Fail(Messages.RoleNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateRole(RoleDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.RoleDataRequired);

            if (dto.RoleID <= 0)
                return Result.Fail(Messages.InvalidRoleID);

            if (string.IsNullOrWhiteSpace(dto.RoleName))
                return Result.Fail(Messages.RoleNameRequired);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateRoleAsync(RoleDTO dto)
        {
            var basicValidation = ValidateUpdateRole(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await RoleData.Exists(dto.RoleID))
                return Result.Fail(Messages.RoleNotFound);

            if (await RoleData.ExistsByNameExcept(dto.RoleName, dto.RoleID))
                return Result.Fail(Messages.RoleNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteRoleAsync(int roleId)
        {
            if (roleId <= 0)
                return Result.Fail(Messages.InvalidRoleID);

            if (!await RoleData.Exists(roleId))
                return Result.Fail(Messages.RoleNotFound);

            if (await RoleData.IsReferencedByUserRoles(roleId))
                return Result.Fail(Messages.RoleStillReferenced);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetRoleAsync(int roleId)
        {
            if (roleId <= 0)
                return Result.Fail(Messages.InvalidRoleID);

            if (!await RoleData.Exists(roleId))
                return Result.Fail(Messages.RoleNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
