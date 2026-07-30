using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.Database
{
    public class TrainingSession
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

        public Coach Coach { get; set; } = null!;
    }
}
