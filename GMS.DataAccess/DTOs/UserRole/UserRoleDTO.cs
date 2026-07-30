namespace GMS.DataAccess.DTOs.UserRole
{
    public class UserRoleDTO
    {
        public int UserRoleID { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public DateTime? AssignedDate { get; set; }

        public UserRoleDTO() { }

        public UserRoleDTO(int userRoleID, int userID, int roleID, DateTime? assignedDate)
        {
            UserRoleID = userRoleID;
            UserID = userID;
            RoleID = roleID;
            AssignedDate = assignedDate;
        }
    }
}
