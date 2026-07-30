using GMS.Business.Common;
using GMS.DataAccess.DTOs.Attendance;
using GMS.DataAccess.EntityData.Attendance;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Validation.Attendance
{
    public static class AttendanceValidation
    {
        public static Result ValidateAddAttendance(AttendanceDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.AttendanceDataRequired);

            if (dto.MemberID <= 0)
                return Result.Fail(Messages.InvalidMemberID);

            if (!Enum.IsDefined(typeof(AttendanceMethod), dto.AttendanceMethod))
                return Result.Fail(Messages.InvalidAttendanceMethod);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddAttendanceAsync(AttendanceDTO dto)
        {
            var basicValidation = ValidateAddAttendance(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await AttendanceData.IsValidMember(dto.MemberID))
                return Result.Fail(Messages.MemberNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateAttendance(AttendanceDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.AttendanceDataRequired);

            if (dto.AttendanceID <= 0)
                return Result.Fail(Messages.InvalidAttendanceID);

            if (dto.MemberID <= 0)
                return Result.Fail(Messages.InvalidMemberID);

            if (!Enum.IsDefined(typeof(AttendanceMethod), dto.AttendanceMethod))
                return Result.Fail(Messages.InvalidAttendanceMethod);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateAttendanceAsync(AttendanceDTO dto)
        {
            var basicValidation = ValidateUpdateAttendance(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await AttendanceData.Exists(dto.AttendanceID))
                return Result.Fail(Messages.AttendanceNotFound);

            if (!await AttendanceData.IsValidMember(dto.MemberID))
                return Result.Fail(Messages.MemberNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateDeleteAttendanceAsync(int attendanceId)
        {
            if (attendanceId <= 0)
                return Result.Fail(Messages.InvalidAttendanceID);

            if (!await AttendanceData.Exists(attendanceId))
                return Result.Fail(Messages.AttendanceNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetAttendanceAsync(int attendanceId)
        {
            if (attendanceId <= 0)
                return Result.Fail(Messages.InvalidAttendanceID);

            if (!await AttendanceData.Exists(attendanceId))
                return Result.Fail(Messages.AttendanceNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
