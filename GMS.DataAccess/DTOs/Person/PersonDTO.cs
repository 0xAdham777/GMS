using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.DTOs.Person
{
    public class PersonDTO
    {
        public int PersonID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? NationalID { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? PicturePath { get; set; }

        public PersonDTO() { }

        public PersonDTO(int personID, string firstName, string lastName, string phoneNumber,
            string? email, string? nationalID, DateOnly? dateOfBirth, Gender gender, string? picturePath)
        {
            PersonID = personID;
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            Email = email;
            NationalID = nationalID;
            DateOfBirth = dateOfBirth;
            Gender = gender;
            PicturePath = picturePath;
        }
    }
}
