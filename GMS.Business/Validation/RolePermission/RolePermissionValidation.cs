using GMS.Business.Common;
using GMS.DataAccess.DTOs.RolePermission;
using GMS.DataAccess.EntityData.RolePermission;

namespace GMS.Business.Validation.RolePermission
{
    public static class RolePermissionValidation
    {
        public static Result ValidateAddRolePermission(RolePermissionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.RolePermissionDataRequired);

            if (dto.RoleID <= 0)
                return Result.Fail(Messages.InvalidRoleID);

            if (dto.PermissionID <= 0)
                return Result.Fail(Messages.InvalidPermissionID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddRolePermissionAsync(RolePermissionDTO dto)
        {
            var basicValidation = ValidateAddRolePermission(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await RolePermissionData.IsValidRole(dto.RoleID))
                return Result.Fail(Messages.RoleNotFound);

            if (!await RolePermissionData.IsValidPermission(dto.PermissionID))
                return Result.Fail(Messages.PermissionNotFound);

            if (await RolePermissionData.ExistsByRoleAndPermission(dto.RoleID, dto.PermissionID))
                return Result.Fail(Messages.RolePermissionAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateRolePermission(RolePermissionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.RolePermissionDataRequired);

            if (dto.RolePermissionID <= 0)
                return Result.Fail(Messages.InvalidRolePermissionID);

            if (dto.RoleID <= 0)
                return Result.Fail(Messages.InvalidRoleID);

            if (dto.PermissionID <= 0)
                return Result.Fail(Messages.InvalidPermissionID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateRolePermissionAsync(RolePermissionDTO dto)
        {
            var basicValidation = ValidateUpdateRolePermission(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await RolePermissionData.Exists(dto.RolePermissionID))
                return Result.Fail(Messages.RolePermissionNotFound);

            if (!await RolePermissionData.IsValidRole(dto.RoleID))
                return Result.Fail(Messages.RoleNotFound);

            if (!await RolePermissionData.IsValidPermission(dto.PermissionID))
                return Result.Fail(Messages.PermissionNotFound);

            if (await RolePermissionData.ExistsByRoleAndPermissionExcept(dto.RoleID, dto.PermissionID, dto.RolePermissionID))
                return Result.Fail(Messages.RolePermissionAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteRolePermissionAsync(int rolePermissionId)
        {
            if (rolePermissionId <= 0)
                return Result.Fail(Messages.InvalidRolePermissionID);

            if (!await RolePermissionData.Exists(rolePermissionId))
                return Result.Fail(Messages.RolePermissionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetRolePermissionAsync(int rolePermissionId)
        {
            if (rolePermissionId <= 0)
                return Result.Fail(Messages.InvalidRolePermissionID);

            if (!await RolePermissionData.Exists(rolePermissionId))
                return Result.Fail(Messages.RolePermissionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
