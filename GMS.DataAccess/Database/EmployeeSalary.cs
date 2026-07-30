namespace GMS.DataAccess.Database
{
    public class EmployeeSalary
    {
        public int EmployeeSalaryID { get; set; }
        public int EmployeeID { get; set; }
        public decimal Salary { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public int CreatedByUserID { get; set; }

        public Employee Employee { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
    }
}
