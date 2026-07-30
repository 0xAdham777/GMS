namespace GMS.DataAccess.DTOs.CoachSpecialization
{
    public class CoachSpecializationDTO
    {
        public int CoachSpecializationID { get; set; }
        public int CoachID { get; set; }
        public int SpecializationTypeID { get; set; }

        public CoachSpecializationDTO() { }

        public CoachSpecializationDTO(int coachSpecializationID, int coachID, int specializationTypeID)
        {
            CoachSpecializationID = coachSpecializationID;
            CoachID = coachID;
            SpecializationTypeID = specializationTypeID;
        }
    }
}
