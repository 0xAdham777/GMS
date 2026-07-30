namespace GMS.DataAccess.DTOs.EmployeeSalary
{
    public class EmployeeSalaryDTO
    {
        public int EmployeeSalaryID { get; set; }
        public int EmployeeID { get; set; }
        public decimal Salary { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public int CreatedByUserID { get; set; }

        public EmployeeSalaryDTO() { }

        public EmployeeSalaryDTO(int employeeSalaryID, int employeeID, decimal salary,
            DateOnly startDate, DateOnly? endDate, int createdByUserID)
        {
            EmployeeSalaryID = employeeSalaryID;
            EmployeeID = employeeID;
            Salary = salary;
            StartDate = startDate;
            EndDate = endDate;
            CreatedByUserID = createdByUserID;
        }
    }
}
