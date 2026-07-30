using GMS.DataAccess.Database;
using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Person;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.Person
{
    public static class PersonData
    {
        public static async Task<PersonDTO?> GetPersonById(int personId)
        {
            using var context = new GymDbContext();

            var person = await context.Persons
                .Where(p => p.PersonID == personId)
                .Select(p => new PersonDTO(
                    p.PersonID,
                    p.FirstName,
                    p.LastName,
                    p.PhoneNumber,
                    p.Email,
                    p.NationalID,
                    p.DateOfBirth,
                    p.Gender,
                    p.PicturePath
                ))
                .FirstOrDefaultAsync();

            return person;
        }

        public static async Task<List<PersonDTO>> GetAllPersons()
        {
            using var context = new GymDbContext();

            return await context.Persons
                .Select(p => new PersonDTO(
                    p.PersonID,
                    p.FirstName,
                    p.LastName,
                    p.PhoneNumber,
                    p.Email,
                    p.NationalID,
                    p.DateOfBirth,
                    p.Gender,
                    p.PicturePath
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewPerson(PersonDTO dto)
        {
            using var context = new GymDbContext();

            var person = new Database.Person
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                NationalID = dto.NationalID,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                PicturePath = dto.PicturePath
            };

            await context.Persons.AddAsync(person);
            
            await context.SaveChangesAsync();

            return person.PersonID;
        }

        public static async Task<bool> UpdatePerson(PersonDTO dto)
        {
            using var context = new GymDbContext();

            var person = await context.Persons.FindAsync(dto.PersonID);

            if (person == null)
                return false;

            person.FirstName = dto.FirstName;
            person.LastName = dto.LastName;
            person.PhoneNumber = dto.PhoneNumber;
            person.Email = dto.Email;
            person.NationalID = dto.NationalID;
            person.DateOfBirth = dto.DateOfBirth;
            person.Gender = dto.Gender;
            person.PicturePath = dto.PicturePath;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeletePerson(int personId)
        {
            using var context = new GymDbContext();

            var person = await context.Persons.FirstOrDefaultAsync(p => p.PersonID == personId);

            if (person == null)
                return false;

            context.Persons.Remove(person);
            
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int personId)
        {
            using var context = new GymDbContext();
            return await context.Persons.AnyAsync(p => p.PersonID == personId);
        }

        public static async Task<bool> ExistsByPhoneNumber(string phoneNumber)
        {
            using var context = new GymDbContext();
            return await context.Persons.AnyAsync(p => p.PhoneNumber == phoneNumber);
        }

        public static async Task<bool> ExistsByEmail(string email)
        {
            using var context = new GymDbContext();
            return await context.Persons.AnyAsync(p => p.Email == email);
        }

        public static async Task<bool> ExistsByNationalID(string nationalID)
        {
            using var context = new GymDbContext();
            return await context.Persons.AnyAsync(p => p.NationalID == nationalID);
        }

        public static async Task<bool> ExistsByPhoneNumberExcept(string phoneNumber, int personId)
        {
            using var context = new GymDbContext();
            return await context.Persons.AnyAsync(p => p.PhoneNumber == phoneNumber && p.PersonID != personId);
        }

        public static async Task<bool> ExistsByEmailExcept(string email, int personId)
        {
            using var context = new GymDbContext();
            return await context.Persons.AnyAsync(p => p.Email == email && p.PersonID != personId);
        }

        public static async Task<bool> ExistsByNationalIDExcept(string nationalID, int personId)
        {
            using var context = new GymDbContext();
            return await context.Persons.AnyAsync(p => p.NationalID == nationalID && p.PersonID != personId);
        }

        public static async Task<(List<PersonDTO> Items, int TotalCount)> GetPersonsPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.Persons.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(p => p.PersonID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PersonDTO(
                    p.PersonID,
                    p.FirstName,
                    p.LastName,
                    p.PhoneNumber,
                    p.Email,
                    p.NationalID,
                    p.DateOfBirth,
                    p.Gender,
                    p.PicturePath
                ))
                .ToListAsync();

            return (items, totalCount);
        }

        public static async Task<List<PersonDTO>> Search(string value)
        {
            using var context = new GymDbContext();

            var searchValue = value.Trim().ToLower();

            return await context.Persons
                .Where(p =>
                    p.FirstName.ToLower().Contains(searchValue) ||
                    p.LastName.ToLower().Contains(searchValue) ||
                    p.PhoneNumber.Contains(searchValue) ||
                    (p.Email != null && p.Email.ToLower().Contains(searchValue)) ||
                    (p.NationalID != null && p.NationalID.Contains(searchValue))
                )
                .Select(p => new PersonDTO(
                    p.PersonID,
                    p.FirstName,
                    p.LastName,
                    p.PhoneNumber,
                    p.Email,
                    p.NationalID,
                    p.DateOfBirth,
                    p.Gender,
                    p.PicturePath
                ))
                .ToListAsync();
        }
    }
}
