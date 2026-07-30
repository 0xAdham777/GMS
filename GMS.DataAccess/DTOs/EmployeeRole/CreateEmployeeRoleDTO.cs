namespace GMS.DataAccess.DTOs.EmployeeRole
{
    public class CreateEmployeeRoleDTO
    {
        public int EmployeeRoleID { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
