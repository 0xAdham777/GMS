namespace GMS.DataAccess.Database
{
    public class UserPermission
    {
        public int UserPermissionID { get; set; }
        public int UserID { get; set; }
        public int PermissionID { get; set; }
        public DateTime? AssignedDate { get; set; }

        public User User { get; set; } = null!;
        public Permission Permission { get; set; } = null!;
    }
}
