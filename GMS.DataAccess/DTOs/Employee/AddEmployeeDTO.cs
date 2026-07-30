namespace GMS.DataAccess.DTOs.Employee
{
    public class AddEmployeeDTO
    {
        public int PersonID { get; set; }
        public int EmployeeRoleID { get; set; }
        public DateOnly HireDate { get; set; }
        public bool IsActive { get; set; }
    }
}
