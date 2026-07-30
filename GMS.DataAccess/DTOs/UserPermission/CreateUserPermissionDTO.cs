namespace GMS.DataAccess.DTOs.UserPermission
{
    public class CreateUserPermissionDTO
    {
        public int UserPermissionID { get; set; }
        public int UserID { get; set; }
        public int PermissionID { get; set; }
        public DateTime? AssignedDate { get; set; }
    }
}
