using GMS.Business.Common;
using GMS.DataAccess.DTOs.UserPermission;
using GMS.DataAccess.EntityData.UserPermission;

namespace GMS.Business.Validation.UserPermission
{
    public static class UserPermissionValidation
    {
        public static Result ValidateAddUserPermission(UserPermissionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.UserPermissionDataRequired);

            if (dto.UserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (dto.PermissionID <= 0)
                return Result.Fail(Messages.InvalidPermissionID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddUserPermissionAsync(UserPermissionDTO dto)
        {
            var basicValidation = ValidateAddUserPermission(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await UserPermissionData.IsValidUser(dto.UserID))
                return Result.Fail(Messages.InvalidUserID);

            if (!await UserPermissionData.IsValidPermission(dto.PermissionID))
                return Result.Fail(Messages.InvalidPermissionID);

            if (await UserPermissionData.ExistsByUserAndPermission(dto.UserID, dto.PermissionID))
                return Result.Fail(Messages.UserPermissionAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateUserPermission(UserPermissionDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.UserPermissionDataRequired);

            if (dto.UserPermissionID <= 0)
                return Result.Fail(Messages.InvalidUserPermissionID);

            if (dto.UserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (dto.PermissionID <= 0)
                return Result.Fail(Messages.InvalidPermissionID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateUserPermissionAsync(UserPermissionDTO dto)
        {
            var basicValidation = ValidateUpdateUserPermission(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await UserPermissionData.Exists(dto.UserPermissionID))
                return Result.Fail(Messages.UserPermissionNotFound);

            if (!await UserPermissionData.IsValidUser(dto.UserID))
                return Result.Fail(Messages.InvalidUserID);

            if (!await UserPermissionData.IsValidPermission(dto.PermissionID))
                return Result.Fail(Messages.InvalidPermissionID);

            if (await UserPermissionData.ExistsByUserAndPermissionExcept(dto.UserID, dto.PermissionID, dto.UserPermissionID))
                return Result.Fail(Messages.UserPermissionAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteUserPermissionAsync(int userPermissionId)
        {
            if (userPermissionId <= 0)
                return Result.Fail(Messages.InvalidUserPermissionID);

            if (!await UserPermissionData.Exists(userPermissionId))
                return Result.Fail(Messages.UserPermissionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetUserPermissionAsync(int userPermissionId)
        {
            if (userPermissionId <= 0)
                return Result.Fail(Messages.InvalidUserPermissionID);

            if (!await UserPermissionData.Exists(userPermissionId))
                return Result.Fail(Messages.UserPermissionNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
