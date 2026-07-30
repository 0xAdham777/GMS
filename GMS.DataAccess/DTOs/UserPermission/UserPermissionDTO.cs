namespace GMS.DataAccess.DTOs.UserPermission
{
    public class UserPermissionDTO
    {
        public int UserPermissionID { get; set; }
        public int UserID { get; set; }
        public int PermissionID { get; set; }
        public DateTime? AssignedDate { get; set; }

        public UserPermissionDTO() { }

        public UserPermissionDTO(int userPermissionID, int userID, int permissionID, DateTime? assignedDate)
        {
            UserPermissionID = userPermissionID;
            UserID = userID;
            PermissionID = permissionID;
            AssignedDate = assignedDate;
        }
    }
}
