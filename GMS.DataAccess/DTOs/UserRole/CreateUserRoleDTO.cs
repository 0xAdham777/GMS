namespace GMS.DataAccess.DTOs.UserRole
{
    public class CreateUserRoleDTO
    {
        public int UserRoleID { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public DateTime? AssignedDate { get; set; }
    }
}
