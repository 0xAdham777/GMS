using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.EmployeeSalary;
using GMS.DataAccess.EntityData.EmployeeSalary;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class EmployeeSalary
    {
        public enMode Mode = enMode.AddNew;

        public int EmployeeSalaryID { get; set; }
        public int EmployeeID { get; set; }
        public decimal Salary { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public int CreatedByUserID { get; set; }

        public EmployeeSalaryDTO ESDTO
        {
            get { return new EmployeeSalaryDTO(EmployeeSalaryID, EmployeeID, Salary, StartDate, EndDate, CreatedByUserID); }
        }

        private readonly EmployeeSalaryDTO? _OldEmployeeSalaryDTO;

        public EmployeeSalary(EmployeeSalaryDTO dto, enMode cMode = enMode.AddNew)
        {
            EmployeeSalaryID = dto.EmployeeSalaryID;
            EmployeeID = dto.EmployeeID;
            Salary = dto.Salary;
            StartDate = dto.StartDate;
            EndDate = dto.EndDate;
            CreatedByUserID = dto.CreatedByUserID;

            if (cMode == enMode.Update)
            {
                _OldEmployeeSalaryDTO = new EmployeeSalaryDTO(dto.EmployeeSalaryID, dto.EmployeeID, dto.Salary,
                    dto.StartDate, dto.EndDate, dto.CreatedByUserID);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewEmployeeSalary()
        {
            try
            {
                EmployeeSalaryID = await EmployeeSalaryData.AddNewEmployeeSalary(ESDTO);

                if (EmployeeSalaryID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.EmployeeSalaryAdded, EmployeeSalaryID);
        }

        private async Task<Result> _UpdateEmployeeSalary()
        {
            try
            {
                bool updated = await EmployeeSalaryData.UpdateEmployeeSalary(ESDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.EmployeeSalaryUpdated);
        }

        public static async Task<List<EmployeeSalaryDTO>> GetAllEmployeeSalaries()
        {
            return await EmployeeSalaryData.GetAllEmployeeSalaries();
        }

        public static async Task<EmployeeSalary?> Find(int employeeSalaryId)
        {
            var dto = await EmployeeSalaryData.GetEmployeeSalaryById(employeeSalaryId);

            if (dto != null)
                return new EmployeeSalary(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewEmployeeSalary();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateEmployeeSalary();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int employeeSalaryId)
        {
            try
            {
                bool deleted = await EmployeeSalaryData.DeleteEmployeeSalary(employeeSalaryId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.EmployeeSalaryDeleted);
        }

        public static async Task<(List<EmployeeSalaryDTO> Items, int TotalCount)> GetEmployeeSalariesPage(int pageNumber, int pageSize)
        {
            return await EmployeeSalaryData.GetEmployeeSalariesPage(pageNumber, pageSize);
        }

        public static async Task<bool> Exists(int employeeSalaryId)
        {
            return await EmployeeSalaryData.Exists(employeeSalaryId);
        }
    }
}
