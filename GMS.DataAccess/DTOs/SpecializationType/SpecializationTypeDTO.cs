namespace GMS.DataAccess.DTOs.SpecializationType
{
    public class SpecializationTypeDTO
    {
        public int SpecializationTypeID { get; set; }
        public string SpecializationName { get; set; } = string.Empty;
        public string? Description { get; set; }

        public SpecializationTypeDTO() { }

        public SpecializationTypeDTO(int specializationTypeID, string specializationName, string? description)
        {
            SpecializationTypeID = specializationTypeID;
            SpecializationName = specializationName;
            Description = description;
        }
    }
}
