namespace GMS.DataAccess.Database
{
    public class Coach
    {
        public int CoachID { get; set; }
        public int EmployeeID { get; set; }
        public string? Bio { get; set; }

        public Employee Employee { get; set; } = null!;
    }
}
