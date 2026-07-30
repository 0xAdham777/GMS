namespace GMS.DataAccess.DTOs.SpecializationType
{
    public class UpdateSpecializationTypeDTO
    {
        public int SpecializationTypeID { get; set; }
        public string SpecializationName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
