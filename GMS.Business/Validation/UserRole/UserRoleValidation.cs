using GMS.Business.Common;
using GMS.DataAccess.DTOs.UserRole;
using GMS.DataAccess.EntityData.UserRole;

namespace GMS.Business.Validation.UserRole
{
    public static class UserRoleValidation
    {
        public static Result ValidateAddUserRole(UserRoleDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.UserRoleDataRequired);

            if (dto.UserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (dto.RoleID <= 0)
                return Result.Fail(Messages.InvalidRoleID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddUserRoleAsync(UserRoleDTO dto)
        {
            var basicValidation = ValidateAddUserRole(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await UserRoleData.IsValidUser(dto.UserID))
                return Result.Fail(Messages.InvalidUserID);

            if (!await UserRoleData.IsValidRole(dto.RoleID))
                return Result.Fail(Messages.InvalidRoleID);

            if (await UserRoleData.ExistsByUserAndRole(dto.UserID, dto.RoleID))
                return Result.Fail(Messages.UserRoleAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateUserRole(UserRoleDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.UserRoleDataRequired);

            if (dto.UserRoleID <= 0)
                return Result.Fail(Messages.InvalidUserRoleID);

            if (dto.UserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (dto.RoleID <= 0)
                return Result.Fail(Messages.InvalidRoleID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateUserRoleAsync(UserRoleDTO dto)
        {
            var basicValidation = ValidateUpdateUserRole(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await UserRoleData.Exists(dto.UserRoleID))
                return Result.Fail(Messages.UserRoleNotFound);

            if (!await UserRoleData.IsValidUser(dto.UserID))
                return Result.Fail(Messages.InvalidUserID);

            if (!await UserRoleData.IsValidRole(dto.RoleID))
                return Result.Fail(Messages.InvalidRoleID);

            if (await UserRoleData.ExistsByUserAndRoleExcept(dto.UserID, dto.RoleID, dto.UserRoleID))
                return Result.Fail(Messages.UserRoleAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteUserRoleAsync(int userRoleId)
        {
            if (userRoleId <= 0)
                return Result.Fail(Messages.InvalidUserRoleID);

            if (!await UserRoleData.Exists(userRoleId))
                return Result.Fail(Messages.UserRoleNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetUserRoleAsync(int userRoleId)
        {
            if (userRoleId <= 0)
                return Result.Fail(Messages.InvalidUserRoleID);

            if (!await UserRoleData.Exists(userRoleId))
                return Result.Fail(Messages.UserRoleNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
