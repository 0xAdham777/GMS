namespace GMS.DataAccess.DTOs.EmployeeRole
{
    public class UpdateEmployeeRoleDTO
    {
        public int EmployeeRoleID { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
