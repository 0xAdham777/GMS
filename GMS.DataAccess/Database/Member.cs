namespace GMS.DataAccess.Database
{
    public class Member
    {
        public int MemberID { get; set; }
        public int PersonID { get; set; }
        public string? RFIDTagCode { get; set; }
        public DateOnly JoinDate { get; set; }
        public bool IsActive { get; set; }

        public Person Person { get; set; } = null!;
    }
}
