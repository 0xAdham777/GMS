using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.EmployeeRole;
using GMS.DataAccess.EntityData.EmployeeRole;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class EmployeeRole
    {
        public enMode Mode = enMode.AddNew;

        public int EmployeeRoleID { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public EmployeeRoleDTO ERDTO
        {
            get { return new EmployeeRoleDTO(EmployeeRoleID, RoleName, Description); }
        }

        private readonly EmployeeRoleDTO? _OldEmployeeRoleDTO;

        public EmployeeRole(EmployeeRoleDTO dto, enMode cMode = enMode.AddNew)
        {
            EmployeeRoleID = dto.EmployeeRoleID;
            RoleName = dto.RoleName;
            Description = dto.Description;

            if (cMode == enMode.Update)
            {
                _OldEmployeeRoleDTO = new EmployeeRoleDTO(dto.EmployeeRoleID, dto.RoleName, dto.Description);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewEmployeeRole()
        {
            try
            {
                EmployeeRoleID = await EmployeeRoleData.AddNewEmployeeRole(ERDTO);

                if (EmployeeRoleID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.EmployeeRoleAdded, EmployeeRoleID);
        }

        private async Task<Result> _UpdateEmployeeRole()
        {
            try
            {
                bool updated = await EmployeeRoleData.UpdateEmployeeRole(ERDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.EmployeeRoleUpdated);
        }

        public static async Task<List<EmployeeRoleDTO>> GetAllEmployeeRoles()
        {
            return await EmployeeRoleData.GetAllEmployeeRoles();
        }

        public static async Task<EmployeeRole?> Find(int employeeRoleId)
        {
            var dto = await EmployeeRoleData.GetEmployeeRoleById(employeeRoleId);

            if (dto != null)
                return new EmployeeRole(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewEmployeeRole();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateEmployeeRole();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int employeeRoleId)
        {
            try
            {
                bool deleted = await EmployeeRoleData.DeleteEmployeeRole(employeeRoleId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.EmployeeRoleDeleted);
        }

        public static async Task<(List<EmployeeRoleDTO> Items, int TotalCount)> GetEmployeeRolesPage(int pageNumber, int pageSize)
        {
            return await EmployeeRoleData.GetEmployeeRolesPage(pageNumber, pageSize);
        }

        public static async Task<bool> Exists(int employeeRoleId)
        {
            return await EmployeeRoleData.Exists(employeeRoleId);
        }
    }
}
