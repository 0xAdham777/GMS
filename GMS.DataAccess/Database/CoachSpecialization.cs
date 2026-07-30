namespace GMS.DataAccess.Database
{
    public class CoachSpecialization
    {
        public int CoachSpecializationID { get; set; }
        public int CoachID { get; set; }
        public int SpecializationTypeID { get; set; }

        public Coach Coach { get; set; } = null!;
        public SpecializationType SpecializationType { get; set; } = null!;
    }
}
