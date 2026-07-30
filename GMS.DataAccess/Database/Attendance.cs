using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.Database
{
    public class Attendance
    {
        public int AttendanceID { get; set; }
        public int MemberID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public AttendanceMethod AttendanceMethod { get; set; }

        public Member Member { get; set; } = null!;
    }
}
