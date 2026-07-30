namespace GMS.DataAccess.DTOs.Role
{
    public class RoleDTO
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public RoleDTO() { }

        public RoleDTO(int roleID, string roleName, string? description)
        {
            RoleID = roleID;
            RoleName = roleName;
            Description = description;
        }
    }
}
