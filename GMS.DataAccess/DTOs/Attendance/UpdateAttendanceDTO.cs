using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.DTOs.Attendance
{
    public class UpdateAttendanceDTO
    {
        public int AttendanceID { get; set; }
        public int MemberID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public AttendanceMethod AttendanceMethod { get; set; }
    }
}
