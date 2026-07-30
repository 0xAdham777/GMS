using GMS.Business.Common;
using GMS.DataAccess.DTOs.Permission;
using GMS.DataAccess.EntityData.Permission;

namespace GMS.Business.Validation.Permission
{
    public static class PermissionValidation
    {
        public static Result ValidateAddPermission(PermissionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.PermissionDataRequired);

            if (string.IsNullOrWhiteSpace(dto.PermissionName))
                return Result.Fail(Messages.PermissionNameRequired);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddPermissionAsync(PermissionDTO dto)
        {
            var basicValidation = ValidateAddPermission(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (await PermissionData.ExistsByName(dto.PermissionName))
                return Result.Fail(Messages.PermissionNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdatePermission(PermissionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.PermissionDataRequired);

            if (dto.PermissionID <= 0)
                return Result.Fail(Messages.InvalidPermissionID);

            if (string.IsNullOrWhiteSpace(dto.PermissionName))
                return Result.Fail(Messages.PermissionNameRequired);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdatePermissionAsync(PermissionDTO dto)
        {
            var basicValidation = ValidateUpdatePermission(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await PermissionData.Exists(dto.PermissionID))
                return Result.Fail(Messages.PermissionNotFound);

            if (await PermissionData.ExistsByNameExcept(dto.PermissionName, dto.PermissionID))
                return Result.Fail(Messages.PermissionNameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeletePermissionAsync(int permissionId)
        {
            if (permissionId <= 0)
                return Result.Fail(Messages.InvalidPermissionID);

            if (!await PermissionData.Exists(permissionId))
                return Result.Fail(Messages.PermissionNotFound);

            if (await PermissionData.IsReferencedByRolePermissions(permissionId) ||
                await PermissionData.IsReferencedByUserPermissions(permissionId))
                return Result.Fail(Messages.PermissionStillReferenced);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetPermissionAsync(int permissionId)
        {
            if (permissionId <= 0)
                return Result.Fail(Messages.InvalidPermissionID);

            if (!await PermissionData.Exists(permissionId))
                return Result.Fail(Messages.PermissionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
