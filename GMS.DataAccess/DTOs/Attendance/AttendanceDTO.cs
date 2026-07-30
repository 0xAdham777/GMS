using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.DTOs.Attendance
{
    public class AttendanceDTO
    {
        public int AttendanceID { get; set; }
        public int MemberID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public AttendanceMethod AttendanceMethod { get; set; }

        public AttendanceDTO() { }

        public AttendanceDTO(int attendanceID, int memberID, DateTime attendanceDate, AttendanceMethod attendanceMethod)
        {
            AttendanceID = attendanceID;
            MemberID = memberID;
            AttendanceDate = attendanceDate;
            AttendanceMethod = attendanceMethod;
        }
    }
}
