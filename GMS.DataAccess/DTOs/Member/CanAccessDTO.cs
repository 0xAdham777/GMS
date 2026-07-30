namespace GMS.DataAccess.DTOs.Member
{
    public class CanAccessDTO
    {
        public int MemberID { get; set; }
        public bool CanAccess { get; set; }
        public string? Reason { get; set; }
    }
}
