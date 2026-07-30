using GMS.Business.Common;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Person;
using GMS.DataAccess.EntityData.Person;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class Person
    {
        public enMode Mode = enMode.AddNew;

        public int PersonID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? NationalID { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? PicturePath { get; set; }

        public PersonDTO PDTO
        {
            get { return new PersonDTO(PersonID, FirstName, LastName, PhoneNumber, Email, NationalID, DateOfBirth, Gender, PicturePath); }
        }

        private readonly PersonDTO? _OldPersonDTO;

        public Person(PersonDTO dto, enMode cMode = enMode.AddNew)
        {
            PersonID = dto.PersonID;
            FirstName = dto.FirstName;
            LastName = dto.LastName;
            PhoneNumber = dto.PhoneNumber;
            Email = dto.Email;
            NationalID = dto.NationalID;
            DateOfBirth = dto.DateOfBirth;
            Gender = dto.Gender;
            PicturePath = dto.PicturePath;

            if (cMode == enMode.Update)
            {
                _OldPersonDTO = new PersonDTO(dto.PersonID, dto.FirstName, dto.LastName, dto.PhoneNumber,
                    dto.Email, dto.NationalID, dto.DateOfBirth, dto.Gender, dto.PicturePath);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewPerson()
        {
            try
            {
                PersonID = await PersonData.AddNewPerson(PDTO);

                if (PersonID <= 0)
                    return Result.Fail(Messages.OperationFailed);

            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.PersonAdded, PersonID);
        }

        private async Task<Result> _UpdatePerson()
        {
            try
            {
                bool updated = await PersonData.UpdatePerson(PDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.PersonUpdated);
        }

        public static async Task<List<PersonDTO>> GetAllPersons()
        {
            return await PersonData.GetAllPersons();
        }

        public static async Task<(List<PersonDTO> Items, int TotalCount)> GetPersonsPage(int pageNumber, int pageSize)
        {
            return await PersonData.GetPersonsPage(pageNumber, pageSize);
        }

        public static async Task<List<PersonDTO>> Search(string value)
        {
            return await PersonData.Search(value);
        }

        public static async Task<Person?> Find(int personId)
        {
            var dto = await PersonData.GetPersonById(personId);

            if (dto != null)
                return new Person(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:

                    result = await _AddNewPerson();

                    if (result.Success)
                        Mode = enMode.Update;

                    return result;

                case enMode.Update:

                    result = await _UpdatePerson();

                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int personId)
        {
            try
            {
                bool deleted = await PersonData.DeletePerson(personId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.PersonDeleted);
        }

        public static async Task<bool> Exists(int personId)
        {
            return await PersonData.Exists(personId);
        }
    }
}
