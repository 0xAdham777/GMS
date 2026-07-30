namespace GMS.DataAccess.DTOs.Member
{
    public class MemberDTO
    {
        public int MemberID { get; set; }
        public int PersonID { get; set; }
        public string? RFIDTagCode { get; set; }
        public DateOnly JoinDate { get; set; }
        public bool IsActive { get; set; }

        public MemberDTO() { }

        public MemberDTO(int memberID, int personID,string? rfidTagCode, DateOnly joinDate, bool isActive)
        {
            MemberID = memberID;
            PersonID = personID;
            RFIDTagCode = rfidTagCode;
            JoinDate = joinDate;
            IsActive = isActive;
        }
    }
}
