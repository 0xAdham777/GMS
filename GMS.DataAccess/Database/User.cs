namespace GMS.DataAccess.Database
{
    public class User
    {
        public int UserID { get; set; }
        public int EmployeeID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public Employee Employee { get; set; } = null!;
    }
}
