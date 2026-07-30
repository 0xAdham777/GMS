namespace GMS.DataAccess.DTOs.RolePermission
{
    public class CreateRolePermissionDTO
    {
        public int RolePermissionID { get; set; }
        public int RoleID { get; set; }
        public int PermissionID { get; set; }
        public DateTime? AssignedDate { get; set; }
    }
}
