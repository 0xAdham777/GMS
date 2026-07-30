namespace GMS.DataAccess.DTOs.RolePermission
{
    public class RolePermissionDTO
    {
        public int RolePermissionID { get; set; }
        public int RoleID { get; set; }
        public int PermissionID { get; set; }
        public DateTime? AssignedDate { get; set; }

        public RolePermissionDTO() { }

        public RolePermissionDTO(int rolePermissionID, int roleID, int permissionID, DateTime? assignedDate)
        {
            RolePermissionID = rolePermissionID;
            RoleID = roleID;
            PermissionID = permissionID;
            AssignedDate = assignedDate;
        }
    }
}
