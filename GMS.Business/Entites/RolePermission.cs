using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.RolePermission;
using GMS.DataAccess.EntityData.RolePermission;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class RolePermission
    {
        public enMode Mode = enMode.AddNew;

        public int RolePermissionID { get; set; }
        public int RoleID { get; set; }
        public int PermissionID { get; set; }
        public DateTime? AssignedDate { get; set; }

        public RolePermissionDTO RPDTO
        {
            get { return new RolePermissionDTO(RolePermissionID, RoleID, PermissionID, AssignedDate); }
        }

        private readonly RolePermissionDTO? _OldRolePermissionDTO;

        public RolePermission(RolePermissionDTO dto, enMode cMode = enMode.AddNew)
        {
            RolePermissionID = dto.RolePermissionID;
            RoleID = dto.RoleID;
            PermissionID = dto.PermissionID;
            AssignedDate = dto.AssignedDate;

            if (cMode == enMode.Update)
            {
                _OldRolePermissionDTO = new RolePermissionDTO(dto.RolePermissionID, dto.RoleID, dto.PermissionID, dto.AssignedDate);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewRolePermission()
        {
            try
            {
                RolePermissionID = await RolePermissionData.AddNewRolePermission(RPDTO);

                if (RolePermissionID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.RolePermissionAdded, RolePermissionID);
        }

        private async Task<Result> _UpdateRolePermission()
        {
            try
            {
                bool updated = await RolePermissionData.UpdateRolePermission(RPDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.RolePermissionUpdated);
        }

        public static async Task<List<RolePermissionDTO>> GetAllRolePermissions()
        {
            return await RolePermissionData.GetAllRolePermissions();
        }

        public static async Task<RolePermission?> Find(int rolePermissionId)
        {
            var dto = await RolePermissionData.GetRolePermissionById(rolePermissionId);

            if (dto != null)
                return new RolePermission(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewRolePermission();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateRolePermission();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int rolePermissionId)
        {
            try
            {
                bool deleted = await RolePermissionData.DeleteRolePermission(rolePermissionId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.RolePermissionDeleted);
        }

        public static async Task<(List<RolePermissionDTO> Items, int TotalCount)> GetRolePermissionsPage(int pageNumber, int pageSize)
        {
            return await RolePermissionData.GetRolePermissionsPage(pageNumber, pageSize);
        }
    }
}
