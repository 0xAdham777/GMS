namespace GMS.DataAccess.DTOs.Member
{
    public class UpdateMemberDTO
    {
        public int MemberID { get; set; }
        public int PersonID { get; set; }
        public string? RFIDTagCode { get; set; }
        public DateOnly JoinDate { get; set; }
        public bool IsActive { get; set; }
    }
}
