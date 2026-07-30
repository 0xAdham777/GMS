using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.User;
using GMS.DataAccess.EntityData.User;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class User
    {
        public enMode Mode = enMode.AddNew;

        public int UserID { get; set; }
        public int EmployeeID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public UserDTO UDTO
        {
            get { return new UserDTO(UserID, EmployeeID, Username, PasswordHash, IsActive); }
        }

        private readonly UserDTO? _OldUserDTO;
        private readonly CreateUserDTO? _CreateUserDTO;

        public User(UserDTO dto, enMode cMode = enMode.AddNew)
        {
            UserID = dto.UserID;
            EmployeeID = dto.EmployeeID;
            Username = dto.Username;
            PasswordHash = dto.PasswordHash;
            IsActive = dto.IsActive;

            if (cMode == enMode.Update)
            {
                _OldUserDTO = new UserDTO(dto.UserID, dto.EmployeeID, dto.Username, dto.PasswordHash, dto.IsActive);
            }

            Mode = cMode;
        }

        public User(CreateUserDTO dto)
        {
            _CreateUserDTO = dto;
            EmployeeID = 0;
            Username = dto.Username;
            PasswordHash = dto.PasswordHash;
            IsActive = dto.IsActive;
            Mode = enMode.AddNew;
        }

        private async Task<Result> _AddNewUser()
        {
            try
            {
                if (_CreateUserDTO != null)
                {
                    using var context = new GymDbContext();
                    using var transaction = await context.Database.BeginTransactionAsync();
                    try
                    {
                        var person = new DataAccess.Database.Person
                        {
                            FirstName = _CreateUserDTO.FirstName,
                            LastName = _CreateUserDTO.LastName,
                            PhoneNumber = _CreateUserDTO.PhoneNumber,
                            Email = _CreateUserDTO.Email,
                            NationalID = _CreateUserDTO.NationalID,
                            DateOfBirth = _CreateUserDTO.DateOfBirth,
                            Gender = _CreateUserDTO.Gender,
                            PicturePath = _CreateUserDTO.PicturePath
                        };

                        await context.Persons.AddAsync(person);
                        await context.SaveChangesAsync();

                        var dbEmployee = new DataAccess.Database.Employee
                        {
                            PersonID = person.PersonID,
                            EmployeeRoleID = _CreateUserDTO.EmployeeRoleID,
                            HireDate = _CreateUserDTO.HireDate,
                            IsActive = _CreateUserDTO.IsActive
                        };

                        await context.Employees.AddAsync(dbEmployee);
                        await context.SaveChangesAsync();

                        var dbUser = new DataAccess.Database.User
                        {
                            EmployeeID = dbEmployee.EmployeeID,
                            Username = _CreateUserDTO.Username,
                            PasswordHash = _CreateUserDTO.PasswordHash,
                            IsActive = _CreateUserDTO.IsActive
                        };

                        await context.Users.AddAsync(dbUser);
                        await context.SaveChangesAsync();

                        await transaction.CommitAsync();

                        UserID = dbUser.UserID;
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
                    UserID = await UserData.AddNewUser(UDTO);

                    if (UserID <= 0)
                        return Result.Fail(Messages.OperationFailed);
                }
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.UserAdded, UserID);
        }

        private async Task<Result> _UpdateUser()
        {
            try
            {
                bool updated = await UserData.UpdateUser(UDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.UserUpdated);
        }

        public static async Task<List<UserDTO>> GetAllUsers()
        {
            return await UserData.GetAllUsers();
        }

        public static async Task<User?> Find(int userId)
        {
            var dto = await UserData.GetUserById(userId);

            if (dto != null)
                return new User(dto, enMode.Update);

            return null;
        }

        public static async Task<User?> GetByUsername(string username)
        {
            var dto = await UserData.GetByUsername(username);

            if (dto != null)
                return new User(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:

                    result = await _AddNewUser();

                    if (result.Success)
                        Mode = enMode.Update;

                    return result;

                case enMode.Update:

                    result = await _UpdateUser();

                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int userId)
        {
            try
            {
                bool deleted = await UserData.DeleteUser(userId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.UserDeleted);
        }

        public static async Task<bool> Exists(int userId)
        {
            return await UserData.Exists(userId);
        }

        public static async Task<(List<UserDTO> Items, int TotalCount)> GetUsersPage(int pageNumber, int pageSize)
        {
            return await UserData.GetUsersPage(pageNumber, pageSize);
        }
    }
}
