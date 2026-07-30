using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.UserPermission;
using GMS.DataAccess.EntityData.UserPermission;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class UserPermission
    {
        public enMode Mode = enMode.AddNew;

        public int UserPermissionID { get; set; }
        public int UserID { get; set; }
        public int PermissionID { get; set; }
        public DateTime? AssignedDate { get; set; }

        public UserPermissionDTO UPDTO
        {
            get { return new UserPermissionDTO(UserPermissionID, UserID, PermissionID, AssignedDate); }
        }

        private readonly UserPermissionDTO? _OldUserPermissionDTO;

        public UserPermission(UserPermissionDTO dto, enMode cMode = enMode.AddNew)
        {
            UserPermissionID = dto.UserPermissionID;
            UserID = dto.UserID;
            PermissionID = dto.PermissionID;
            AssignedDate = dto.AssignedDate;

            if (cMode == enMode.Update)
            {
                _OldUserPermissionDTO = new UserPermissionDTO(dto.UserPermissionID, dto.UserID, dto.PermissionID, dto.AssignedDate);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewUserPermission()
        {
            try
            {
                UserPermissionID = await UserPermissionData.AddNewUserPermission(UPDTO);

                if (UserPermissionID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.UserPermissionAdded, UserPermissionID);
        }

        private async Task<Result> _UpdateUserPermission()
        {
            try
            {
                bool updated = await UserPermissionData.UpdateUserPermission(UPDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.UserPermissionUpdated);
        }

        public static async Task<List<UserPermissionDTO>> GetAllUserPermissions()
        {
            return await UserPermissionData.GetAllUserPermissions();
        }

        public static async Task<UserPermission?> Find(int userPermissionId)
        {
            var dto = await UserPermissionData.GetUserPermissionById(userPermissionId);

            if (dto != null)
                return new UserPermission(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:

                    result = await _AddNewUserPermission();

                    if (result.Success)
                        Mode = enMode.Update;

                    return result;

                case enMode.Update:

                    result = await _UpdateUserPermission();

                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int userPermissionId)
        {
            try
            {
                bool deleted = await UserPermissionData.DeleteUserPermission(userPermissionId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.UserPermissionDeleted);
        }

        public static async Task<(List<UserPermissionDTO> Items, int TotalCount)> GetUserPermissionsPage(int pageNumber, int pageSize)
        {
            return await UserPermissionData.GetUserPermissionsPage(pageNumber, pageSize);
        }
    }
}
