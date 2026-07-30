namespace GMS.DataAccess.DTOs.Permission
{
    public class UpdatePermissionDTO
    {
        public int PermissionID { get; set; }
        public string PermissionName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
