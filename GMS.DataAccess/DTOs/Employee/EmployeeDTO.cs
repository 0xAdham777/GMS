namespace GMS.DataAccess.DTOs.Employee
{
    public class EmployeeDTO
    {
        public int EmployeeID { get; set; }
        public int PersonID { get; set; }
        public int EmployeeRoleID { get; set; }
        public DateOnly HireDate { get; set; }
        public bool IsActive { get; set; }

        public EmployeeDTO() { }

        public EmployeeDTO(int employeeID, int personID, int employeeRoleID, DateOnly hireDate, bool isActive)
        {
            EmployeeID = employeeID;
            PersonID = personID;
            EmployeeRoleID = employeeRoleID;
            HireDate = hireDate;
            IsActive = isActive;
        }
    }
}
