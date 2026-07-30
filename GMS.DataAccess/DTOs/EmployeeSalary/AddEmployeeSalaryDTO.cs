namespace GMS.DataAccess.DTOs.EmployeeSalary
{
    public class AddEmployeeSalaryDTO
    {
        public int EmployeeID { get; set; }
        public decimal Salary { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public int CreatedByUserID { get; set; }
    }
}
