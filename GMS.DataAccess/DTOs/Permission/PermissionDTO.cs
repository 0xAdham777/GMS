namespace GMS.DataAccess.DTOs.Permission
{
    public class PermissionDTO
    {
        public int PermissionID { get; set; }
        public string PermissionName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public PermissionDTO() { }

        public PermissionDTO(int permissionID, string permissionName, string? description)
        {
            PermissionID = permissionID;
            PermissionName = permissionName;
            Description = description;
        }
    }
}
