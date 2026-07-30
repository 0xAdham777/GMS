using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Employee;
using GMS.DataAccess.EntityData.Employee;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class Employee
    {
        public enMode Mode = enMode.AddNew;

        public int EmployeeID { get; set; }
        public int PersonID { get; set; }
        public int EmployeeRoleID { get; set; }
        public DateOnly HireDate { get; set; }
        public bool IsActive { get; set; }

        public EmployeeDTO EDTO
        {
            get { return new EmployeeDTO(EmployeeID, PersonID, EmployeeRoleID, HireDate, IsActive); }
        }

        private readonly EmployeeDTO? _OldEmployeeDTO;
        private readonly CreateEmployeeDTO? _CreateEmployeeDTO;

        public Employee(EmployeeDTO dto, enMode cMode = enMode.AddNew)
        {
            EmployeeID = dto.EmployeeID;
            PersonID = dto.PersonID;
            EmployeeRoleID = dto.EmployeeRoleID;
            HireDate = dto.HireDate;
            IsActive = dto.IsActive;

            if (cMode == enMode.Update)
            {
                _OldEmployeeDTO = new EmployeeDTO(dto.EmployeeID, dto.PersonID, dto.EmployeeRoleID, dto.HireDate, dto.IsActive);
            }

            Mode = cMode;
        }

        public Employee(CreateEmployeeDTO dto)
        {
            _CreateEmployeeDTO = dto;
            PersonID = 0;
            EmployeeRoleID = dto.EmployeeRoleID;
            HireDate = dto.HireDate;
            IsActive = dto.IsActive;
            Mode = enMode.AddNew;
        }

        private async Task<Result> _AddNew()
        {
            try
            {
                if (_CreateEmployeeDTO != null)
                {
                    using var context = new GymDbContext();

                    using var transaction = await context.Database.BeginTransactionAsync();
                    try
                    {
                        var person = new DataAccess.Database.Person
                        {
                            FirstName = _CreateEmployeeDTO.FirstName,
                            LastName = _CreateEmployeeDTO.LastName,
                            PhoneNumber = _CreateEmployeeDTO.PhoneNumber,
                            Email = _CreateEmployeeDTO.Email,
                            NationalID = _CreateEmployeeDTO.NationalID,
                            DateOfBirth = _CreateEmployeeDTO.DateOfBirth,
                            Gender = _CreateEmployeeDTO.Gender,
                            PicturePath = _CreateEmployeeDTO.PicturePath
                        };

                        await context.Persons.AddAsync(person);
                        await context.SaveChangesAsync();

                        var dbEmployee = new DataAccess.Database.Employee
                        {
                            PersonID = person.PersonID,
                            EmployeeRoleID = _CreateEmployeeDTO.EmployeeRoleID,
                            HireDate = _CreateEmployeeDTO.HireDate,
                            IsActive = _CreateEmployeeDTO.IsActive
                        };

                        await context.Employees.AddAsync(dbEmployee);
                        await context.SaveChangesAsync();

                        var dbSalary = new DataAccess.Database.EmployeeSalary
                        {
                            EmployeeID = dbEmployee.EmployeeID,
                            Salary = _CreateEmployeeDTO.Salary,
                            StartDate = _CreateEmployeeDTO.SalaryStartDate,
                            EndDate = _CreateEmployeeDTO.SalaryEndDate,
                            CreatedByUserID = _CreateEmployeeDTO.CreatedByUserID
                        };

                        await context.EmployeeSalaries.AddAsync(dbSalary);
                        await context.SaveChangesAsync();

                        await transaction.CommitAsync();

                        EmployeeID = dbEmployee.EmployeeID;
                        PersonID = person.PersonID;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        return Result.Fail(Messages.ExceptionError);
                    }
                }
                else
                {
                    EmployeeID = await EmployeeData.AddNewEmployee(EDTO);

                    if (EmployeeID <= 0)
                        return Result.Fail(Messages.OperationFailed);
                }
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.EmployeeAdded, EmployeeID);
        }

        private async Task<Result> _Update()
        {
            try
            {
                bool updated = await EmployeeData.UpdateEmployee(EDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.EmployeeUpdated);
        }

        public static async Task<List<EmployeeDTO>> GetAllEmployees()
        {
            return await EmployeeData.GetAllEmployees();
        }

        public static async Task<Employee?> Find(int employeeId)
        {
            var dto = await EmployeeData.GetEmployeeById(employeeId);

            if (dto != null)
                return new Employee(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNew();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _Update();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int employeeId)
        {
            try
            {
                bool deleted = await EmployeeData.DeleteEmployee(employeeId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.EmployeeDeleted);
        }

        public static async Task<(List<EmployeeDTO> Items, int TotalCount)> GetEmployeesPage(int pageNumber, int pageSize)
        {
            return await EmployeeData.GetEmployeesPage(pageNumber, pageSize);
        }

        public static async Task<bool> Exists(int employeeId)
        {
            return await EmployeeData.Exists(employeeId);
        }
    }
}
