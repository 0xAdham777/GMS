namespace GMS.DataAccess.DTOs.Employee
{
    public class UpdateEmployeeDTO
    {
        public int EmployeeID { get; set; }
        public int PersonID { get; set; }
        public int EmployeeRoleID { get; set; }
        public DateOnly HireDate { get; set; }
        public bool IsActive { get; set; }
    }
}
