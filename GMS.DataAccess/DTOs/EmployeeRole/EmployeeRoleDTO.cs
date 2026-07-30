namespace GMS.DataAccess.DTOs.EmployeeRole
{
    public class EmployeeRoleDTO
    {
        public int EmployeeRoleID { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public EmployeeRoleDTO() { }

        public EmployeeRoleDTO(int employeeRoleID, string roleName, string? description)
        {
            EmployeeRoleID = employeeRoleID;
            RoleName = roleName;
            Description = description;
        }
    }
}
