using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.Database
{
    public class TrainingSessionMember
    {
        public int TrainingSessionMemberID { get; set; }
        public int TrainingSessionID { get; set; }
        public int MemberID { get; set; }
        public DateTime JoinDate { get; set; }
        public SessionMemberStatus Status { get; set; }

        public TrainingSession TrainingSession { get; set; } = null!;
        public Member Member { get; set; } = null!;
    }
}
