namespace GMS.DataAccess.DTOs.User
{
    public class UserDTO
    {
        public int UserID { get; set; }
        public int EmployeeID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public UserDTO() { }

        public UserDTO(int userID, int employeeID, string username, string passwordHash, bool isActive)
        {
            UserID = userID;
            EmployeeID = employeeID;
            Username = username;
            PasswordHash = passwordHash;
            IsActive = isActive;
        }
    }
}
