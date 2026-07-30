using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Coach;
using GMS.DataAccess.EntityData.Coach;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class Coach
    {
        public enMode Mode = enMode.AddNew;

        public int CoachID { get; set; }
        public int EmployeeID { get; set; }
        public string? Bio { get; set; }

        public CoachDTO CDTO
        {
            get { return new CoachDTO(CoachID, EmployeeID, Bio); }
        }

        private readonly CoachDTO? _OldCoachDTO;
        private readonly CreateCoachDTO? _CreateCoachDTO;

        public Coach(CoachDTO dto, enMode cMode = enMode.AddNew)
        {
            CoachID = dto.CoachID;
            EmployeeID = dto.EmployeeID;
            Bio = dto.Bio;

            if (cMode == enMode.Update)
            {
                _OldCoachDTO = new CoachDTO(dto.CoachID, dto.EmployeeID, dto.Bio);
            }

            Mode = cMode;
        }

        public Coach(CreateCoachDTO dto)
        {
            _CreateCoachDTO = dto;
            EmployeeID = 0;
            Bio = dto.Bio;
            Mode = enMode.AddNew;
        }

        private async Task<Result> _AddNewCoach()
        {
            try
            {
                if (_CreateCoachDTO != null)
                {
                    using var context = new GymDbContext();
                    using var transaction = await context.Database.BeginTransactionAsync();
                    try
                    {
                        var person = new DataAccess.Database.Person
                        {
                            FirstName = _CreateCoachDTO.FirstName,
                            LastName = _CreateCoachDTO.LastName,
                            PhoneNumber = _CreateCoachDTO.PhoneNumber,
                            Email = _CreateCoachDTO.Email,
                            NationalID = _CreateCoachDTO.NationalID,
                            DateOfBirth = _CreateCoachDTO.DateOfBirth,
                            Gender = _CreateCoachDTO.Gender,
                            PicturePath = _CreateCoachDTO.PicturePath
                        };

                        await context.Persons.AddAsync(person);
                        await context.SaveChangesAsync();

                        var dbEmployee = new DataAccess.Database.Employee
                        {
                            PersonID = person.PersonID,
                            EmployeeRoleID = _CreateCoachDTO.EmployeeRoleID,
                            HireDate = _CreateCoachDTO.HireDate,
                            IsActive = _CreateCoachDTO.IsActive
                        };

                        await context.Employees.AddAsync(dbEmployee);
                        await context.SaveChangesAsync();

                        var dbCoach = new DataAccess.Database.Coach
                        {
                            EmployeeID = dbEmployee.EmployeeID,
                            Bio = _CreateCoachDTO.Bio
                        };

                        await context.Coaches.AddAsync(dbCoach);
                        await context.SaveChangesAsync();

                        await transaction.CommitAsync();

                        CoachID = dbCoach.CoachID;
                        EmployeeID = dbEmployee.EmployeeID;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        return Result.Fail(Messages.ExceptionError);
                    }
                }
                else
                {
                    CoachID = await CoachData.AddNewCoach(CDTO);

                    if (CoachID <= 0)
                        return Result.Fail(Messages.OperationFailed);
                }
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.CoachAdded, CoachID);
        }

        private async Task<Result> _UpdateCoach()
        {
            try
            {
                bool updated = await CoachData.UpdateCoach(CDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.CoachUpdated);
        }

        public static async Task<List<CoachDTO>> GetAllCoaches()
        {
            return await CoachData.GetAllCoaches();
        }

        public static async Task<List<CoachDTO>> Search(string value)
        {
            return await CoachData.Search(value);
        }

        public static async Task<Coach?> Find(int coachId)
        {
            var dto = await CoachData.GetCoachById(coachId);

            if (dto != null)
                return new Coach(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewCoach();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateCoach();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int coachId)
        {
            try
            {
                bool deleted = await CoachData.DeleteCoach(coachId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.CoachDeleted);
        }

        public static async Task<(List<CoachDTO> Items, int TotalCount)> GetCoachesPage(int pageNumber, int pageSize)
        {
            return await CoachData.GetCoachesPage(pageNumber, pageSize);
        }

        public static async Task<bool> Exists(int coachId)
        {
            return await CoachData.Exists(coachId);
        }
    }
}
