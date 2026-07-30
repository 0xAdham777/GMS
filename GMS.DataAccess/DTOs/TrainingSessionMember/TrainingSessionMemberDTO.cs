using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.DTOs.TrainingSessionMember
{
    public class TrainingSessionMemberDTO
    {
        public int TrainingSessionMemberID { get; set; }
        public int TrainingSessionID { get; set; }
        public int MemberID { get; set; }
        public DateTime JoinDate { get; set; }
        public SessionMemberStatus Status { get; set; }

        public TrainingSessionMemberDTO() { }

        public TrainingSessionMemberDTO(int trainingSessionMemberID, int trainingSessionID, int memberID,
            DateTime joinDate, SessionMemberStatus status)
        {
            TrainingSessionMemberID = trainingSessionMemberID;
            TrainingSessionID = trainingSessionID;
            MemberID = memberID;
            JoinDate = joinDate;
            Status = status;
        }
    }
}
