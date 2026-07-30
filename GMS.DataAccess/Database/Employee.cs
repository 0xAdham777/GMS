namespace GMS.DataAccess.Database
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public int PersonID { get; set; }
        public int EmployeeRoleID { get; set; }
        public DateOnly HireDate { get; set; }
        public bool IsActive { get; set; }

        public Person Person { get; set; } = null!;
        public EmployeeRole EmployeeRole { get; set; } = null!;
    }
}
