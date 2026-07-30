namespace GMS.DataAccess.DTOs.Member
{
    public class AddMemberDTO
    {
        public int PersonID { get; set; }
        public string? RFIDTagCode { get; set; }
        public DateOnly? JoinDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
