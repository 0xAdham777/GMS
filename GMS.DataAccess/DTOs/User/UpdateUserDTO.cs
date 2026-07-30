namespace GMS.DataAccess.DTOs.User
{
    public class UpdateUserDTO
    {
        public int UserID { get; set; }
        public int EmployeeID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? PasswordHash { get; set; }
        public bool IsActive { get; set; }
    }
}
