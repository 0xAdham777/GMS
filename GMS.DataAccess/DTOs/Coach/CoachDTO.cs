namespace GMS.DataAccess.DTOs.Coach
{
    public class CoachDTO
    {
        public int CoachID { get; set; }
        public int EmployeeID { get; set; }
        public string? Bio { get; set; }

        public CoachDTO() { }

        public CoachDTO(int coachID, int employeeID, string? bio)
        {
            CoachID = coachID;
            EmployeeID = employeeID;
            Bio = bio;
        }
    }
}
