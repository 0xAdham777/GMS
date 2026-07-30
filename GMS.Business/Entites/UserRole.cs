using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.UserRole;
using GMS.DataAccess.EntityData.UserRole;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class UserRole
    {
        public enMode Mode = enMode.AddNew;

        public int UserRoleID { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public DateTime? AssignedDate { get; set; }

        public UserRoleDTO URDTO
        {
            get { return new UserRoleDTO(UserRoleID, UserID, RoleID, AssignedDate); }
        }

        private readonly UserRoleDTO? _OldUserRoleDTO;

        public UserRole(UserRoleDTO dto, enMode cMode = enMode.AddNew)
        {
            UserRoleID = dto.UserRoleID;
            UserID = dto.UserID;
            RoleID = dto.RoleID;
            AssignedDate = dto.AssignedDate;

            if (cMode == enMode.Update)
            {
                _OldUserRoleDTO = new UserRoleDTO(dto.UserRoleID, dto.UserID, dto.RoleID, dto.AssignedDate);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewUserRole()
        {
            try
            {
                UserRoleID = await UserRoleData.AddNewUserRole(URDTO);

                if (UserRoleID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.UserRoleAdded, UserRoleID);
        }

        private async Task<Result> _UpdateUserRole()
        {
            try
            {
                bool updated = await UserRoleData.UpdateUserRole(URDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.UserRoleUpdated);
        }

        public static async Task<List<UserRoleDTO>> GetAllUserRoles()
        {
            return await UserRoleData.GetAllUserRoles();
        }

        public static async Task<UserRole?> Find(int userRoleId)
        {
            var dto = await UserRoleData.GetUserRoleById(userRoleId);

            if (dto != null)
                return new UserRole(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:

                    result = await _AddNewUserRole();

                    if (result.Success)
                        Mode = enMode.Update;

                    return result;

                case enMode.Update:

                    result = await _UpdateUserRole();

                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int userRoleId)
        {
            try
            {
                bool deleted = await UserRoleData.DeleteUserRole(userRoleId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.UserRoleDeleted);
        }

        public static async Task<(List<UserRoleDTO> Items, int TotalCount)> GetUserRolesPage(int pageNumber, int pageSize)
        {
            return await UserRoleData.GetUserRolesPage(pageNumber, pageSize);
        }
    }
}
