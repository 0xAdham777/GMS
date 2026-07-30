using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.DTOs.Employee
{
    public class CreateEmployeeDTO
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? NationalID { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? PicturePath { get; set; }

        public int EmployeeRoleID { get; set; }
        public DateOnly HireDate { get; set; }
        public bool IsActive { get; set; }

        public decimal Salary { get; set; }
        public DateOnly SalaryStartDate { get; set; }
        public DateOnly? SalaryEndDate { get; set; }
        public int CreatedByUserID { get; set; }
    }
}
