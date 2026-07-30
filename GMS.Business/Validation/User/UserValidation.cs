using GMS.Business.Common;
using GMS.DataAccess.DTOs.User;
using GMS.DataAccess.EntityData.Employee;
using GMS.DataAccess.EntityData.Person;
using GMS.DataAccess.EntityData.User;

namespace GMS.Business.Validation.User
{
    public static class UserValidation
    {
        public static Result ValidateAddUser(UserDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.UserDataRequired);

            if (dto.EmployeeID <= 0)
                return Result.Fail(Messages.InvalidEmployeeID);

            if (string.IsNullOrWhiteSpace(dto.Username))
                return Result.Fail(Messages.UsernameAlreadyExists);

            if (string.IsNullOrWhiteSpace(dto.PasswordHash))
                return Result.Fail(Messages.PasswordRequired);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddUserAsync(UserDTO dto)
        {
            var basicValidation = ValidateAddUser(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await UserData.IsValidEmployee(dto.EmployeeID))
                return Result.Fail(Messages.InvalidEmployeeID);

            if (await UserData.ExistsByEmployeeId(dto.EmployeeID))
                return Result.Fail(Messages.UserAlreadyExistsForEmployee);

            if (await UserData.ExistsByUsername(dto.Username))
                return Result.Fail(Messages.UsernameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateCreateUser(CreateUserDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.UserDataRequired);

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                return Result.Fail(Messages.FirstNameRequired);

            if (string.IsNullOrWhiteSpace(dto.LastName))
                return Result.Fail(Messages.LastNameRequired);

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
                return Result.Fail(Messages.PhoneNumberRequired);

            if (dto.EmployeeRoleID <= 0)
                return Result.Fail(Messages.InvalidEmployeeRoleID);

            if (string.IsNullOrWhiteSpace(dto.Username))
                return Result.Fail(Messages.UsernameAlreadyExists);

            if (string.IsNullOrWhiteSpace(dto.PasswordHash))
                return Result.Fail(Messages.PasswordRequired);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateCreateUserAsync(CreateUserDTO dto)
        {
            var basicValidation = ValidateCreateUser(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (await PersonData.ExistsByPhoneNumber(dto.PhoneNumber))
                return Result.Fail(Messages.PhoneNumberAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.Email) && await PersonData.ExistsByEmail(dto.Email))
                return Result.Fail(Messages.EmailAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.NationalID) && await PersonData.ExistsByNationalID(dto.NationalID))
                return Result.Fail(Messages.NationalIDAlreadyExists);

            if (!await EmployeeData.IsValidEmployeeRole(dto.EmployeeRoleID))
                return Result.Fail(Messages.InvalidEmployeeRoleID);

            if (await UserData.ExistsByUsername(dto.Username))
                return Result.Fail(Messages.UsernameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateUser(UserDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.UserDataRequired);

            if (dto.UserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (dto.EmployeeID <= 0)
                return Result.Fail(Messages.InvalidEmployeeID);

            if (string.IsNullOrWhiteSpace(dto.Username))
                return Result.Fail(Messages.UsernameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateUserAsync(UserDTO dto)
        {
            var basicValidation = ValidateUpdateUser(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await UserData.Exists(dto.UserID))
                return Result.Fail(Messages.UserNotFound);

            if (!await UserData.IsValidEmployee(dto.EmployeeID))
                return Result.Fail(Messages.InvalidEmployeeID);

            if (await UserData.ExistsByUsernameExcept(dto.Username, dto.UserID))
                return Result.Fail(Messages.UsernameAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteUserAsync(int userId)
        {
            if (userId <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (!await UserData.Exists(userId))
                return Result.Fail(Messages.UserNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetUserAsync(int userId)
        {
            if (userId <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (!await UserData.Exists(userId))
                return Result.Fail(Messages.UserNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
