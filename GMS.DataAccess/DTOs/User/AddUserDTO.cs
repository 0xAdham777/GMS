namespace GMS.DataAccess.DTOs.User
{
    public class AddUserDTO
    {
        public int EmployeeID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
