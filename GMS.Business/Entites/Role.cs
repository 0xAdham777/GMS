using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Role;
using GMS.DataAccess.EntityData.Role;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class Role
    {
        public enMode Mode = enMode.AddNew;

        public int RoleID { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public RoleDTO RDTO
        {
            get { return new RoleDTO(RoleID, RoleName, Description); }
        }

        private readonly RoleDTO? _OldRoleDTO;

        public Role(RoleDTO dto, enMode cMode = enMode.AddNew)
        {
            RoleID = dto.RoleID;
            RoleName = dto.RoleName;
            Description = dto.Description;

            if (cMode == enMode.Update)
            {
                _OldRoleDTO = new RoleDTO(dto.RoleID, dto.RoleName, dto.Description);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewRole()
        {
            try
            {
                RoleID = await RoleData.AddNewRole(RDTO);

                if (RoleID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.RoleAdded, RoleID);
        }

        private async Task<Result> _UpdateRole()
        {
            try
            {
                bool updated = await RoleData.UpdateRole(RDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.RoleUpdated);
        }

        public static async Task<List<RoleDTO>> GetAllRoles()
        {
            return await RoleData.GetAllRoles();
        }

        public static async Task<Role?> Find(int roleId)
        {
            var dto = await RoleData.GetRoleById(roleId);

            if (dto != null)
                return new Role(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewRole();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateRole();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int roleId)
        {
            try
            {
                bool deleted = await RoleData.DeleteRole(roleId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.RoleDeleted);
        }

        public static async Task<bool> Exists(int roleId)
        {
            return await RoleData.Exists(roleId);
        }

        public static async Task<(List<RoleDTO> Items, int TotalCount)> GetRolesPage(int pageNumber, int pageSize)
        {
            return await RoleData.GetRolesPage(pageNumber, pageSize);
        }
    }
}
