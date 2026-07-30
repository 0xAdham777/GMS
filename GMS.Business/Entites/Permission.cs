using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Permission;
using GMS.DataAccess.EntityData.Permission;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class Permission
    {
        public enMode Mode = enMode.AddNew;

        public int PermissionID { get; set; }
        public string PermissionName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public PermissionDTO PDTO
        {
            get { return new PermissionDTO(PermissionID, PermissionName, Description); }
        }

        private readonly PermissionDTO? _OldPermissionDTO;

        public Permission(PermissionDTO dto, enMode cMode = enMode.AddNew)
        {
            PermissionID = dto.PermissionID;
            PermissionName = dto.PermissionName;
            Description = dto.Description;

            if (cMode == enMode.Update)
            {
                _OldPermissionDTO = new PermissionDTO(dto.PermissionID, dto.PermissionName, dto.Description);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewPermission()
        {
            try
            {
                PermissionID = await PermissionData.AddNewPermission(PDTO);

                if (PermissionID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.PermissionAdded, PermissionID);
        }

        private async Task<Result> _UpdatePermission()
        {
            try
            {
                bool updated = await PermissionData.UpdatePermission(PDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.PermissionUpdated);
        }

        public static async Task<List<PermissionDTO>> GetAllPermissions()
        {
            return await PermissionData.GetAllPermissions();
        }

        public static async Task<Permission?> Find(int permissionId)
        {
            var dto = await PermissionData.GetPermissionById(permissionId);

            if (dto != null)
                return new Permission(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewPermission();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdatePermission();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int permissionId)
        {
            try
            {
                bool deleted = await PermissionData.DeletePermission(permissionId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.PermissionDeleted);
        }

        public static async Task<bool> Exists(int permissionId)
        {
            return await PermissionData.Exists(permissionId);
        }

        public static async Task<(List<PermissionDTO> Items, int TotalCount)> GetPermissionsPage(int pageNumber, int pageSize)
        {
            return await PermissionData.GetPermissionsPage(pageNumber, pageSize);
        }
    }
}
