using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.DTOs.TrainingSession
{
    public class TrainingSessionDTO
    {
        public int TrainingSessionID { get; set; }
        public int CoachID { get; set; }
        public SessionType SessionType { get; set; }
        public string SessionName { get; set; } = string.Empty;
        public DateOnly SessionDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int Capacity { get; set; }
        public string? Description { get; set; }

        public TrainingSessionDTO() { }

        public TrainingSessionDTO(int trainingSessionID, int coachID, SessionType sessionType,
            string sessionName, DateOnly sessionDate, TimeOnly startTime, TimeOnly endTime,
            int capacity, string? description)
        {
            TrainingSessionID = trainingSessionID;
            CoachID = coachID;
            SessionType = sessionType;
            SessionName = sessionName;
            SessionDate = sessionDate;
            StartTime = startTime;
            EndTime = endTime;
            Capacity = capacity;
            Description = description;
        }
    }
}
