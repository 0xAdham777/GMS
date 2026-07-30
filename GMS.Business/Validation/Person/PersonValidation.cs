using GMS.Business.Common;
using GMS.DataAccess.DTOs.Person;
using GMS.DataAccess.EntityData.Person;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Validation.Person
{
    public static class PersonValidation
    {
        public static Result ValidateAddPerson(PersonDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.PersonDataRequired);

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                return Result.Fail(Messages.FirstNameRequired);

            if (string.IsNullOrWhiteSpace(dto.LastName))
                return Result.Fail(Messages.LastNameRequired);

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
                return Result.Fail(Messages.PhoneNumberRequired);

            if (!Enum.IsDefined(typeof(Gender), dto.Gender))
                return Result.Fail(Messages.InvalidGender);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddPersonAsync(PersonDTO dto)
        {
            var basicValidation = ValidateAddPerson(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (await PersonData.ExistsByPhoneNumber(dto.PhoneNumber))
                return Result.Fail(Messages.PhoneNumberAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.Email) && await PersonData.ExistsByEmail(dto.Email))
                return Result.Fail(Messages.EmailAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.NationalID) && await PersonData.ExistsByNationalID(dto.NationalID))
                return Result.Fail(Messages.NationalIDAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdatePerson(PersonDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.PersonDataRequired);

            if (dto.PersonID <= 0)
                return Result.Fail(Messages.InvalidPersonID);

            if (string.IsNullOrWhiteSpace(dto.FirstName))
                return Result.Fail(Messages.FirstNameRequired);

            if (string.IsNullOrWhiteSpace(dto.LastName))
                return Result.Fail(Messages.LastNameRequired);

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
                return Result.Fail(Messages.PhoneNumberRequired);

            if (!Enum.IsDefined(typeof(Gender), dto.Gender))
                return Result.Fail(Messages.InvalidGender);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdatePersonAsync(PersonDTO dto)
        {
            var basicValidation = ValidateUpdatePerson(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await PersonData.Exists(dto.PersonID))
                return Result.Fail(Messages.PersonNotFound);

            if (await PersonData.ExistsByPhoneNumberExcept(dto.PhoneNumber, dto.PersonID))
                return Result.Fail(Messages.PhoneNumberAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.Email) && await PersonData.ExistsByEmailExcept(dto.Email, dto.PersonID))
                return Result.Fail(Messages.EmailAlreadyExists);

            if (!string.IsNullOrWhiteSpace(dto.NationalID) && await PersonData.ExistsByNationalIDExcept(dto.NationalID, dto.PersonID))
                return Result.Fail(Messages.NationalIDAlreadyExists);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeletePersonAsync(int personId)
        {
            if (personId <= 0)
                return Result.Fail(Messages.InvalidPersonID);

            if (!await PersonData.Exists(personId))
                return Result.Fail(Messages.PersonNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetPersonAsync(int personId)
        {
            if (personId <= 0)
                return Result.Fail(Messages.InvalidPersonID);

            if (!await PersonData.Exists(personId))
                return Result.Fail(Messages.PersonNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
