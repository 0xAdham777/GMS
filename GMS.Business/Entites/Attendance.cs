using GMS.Business.Common;
using GMS.DataAccess.DTOs.Attendance;
using GMS.DataAccess.EntityData.Attendance;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class Attendance
    {
        public enMode Mode = enMode.AddNew;

        public int AttendanceID { get; set; }
        public int MemberID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public AttendanceMethod AttendanceMethod { get; set; }

        public AttendanceDTO ADTO
        {
            get { return new AttendanceDTO(AttendanceID, MemberID, AttendanceDate, AttendanceMethod); }
        }

        private readonly AttendanceDTO? _OldAttendanceDTO;

        public Attendance(AttendanceDTO dto, enMode cMode = enMode.AddNew)
        {
            AttendanceID = dto.AttendanceID;
            MemberID = dto.MemberID;
            AttendanceDate = dto.AttendanceDate;
            AttendanceMethod = dto.AttendanceMethod;

            if (cMode == enMode.Update)
            {
                _OldAttendanceDTO = new AttendanceDTO(dto.AttendanceID, dto.MemberID, dto.AttendanceDate, dto.AttendanceMethod);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewAttendance()
        {
            try
            {
                AttendanceID = await AttendanceData.AddNewAttendance(ADTO);

                if (AttendanceID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.AttendanceAdded, AttendanceID);
        }

        private async Task<Result> _UpdateAttendance()
        {
            try
            {
                bool updated = await AttendanceData.UpdateAttendance(ADTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.AttendanceUpdated);
        }

        public static async Task<List<AttendanceDTO>> GetAllAttendances()
        {
            return await AttendanceData.GetAllAttendances();
        }

        public static async Task<List<AttendanceDTO>> GetByMemberId(int memberId)
        {
            return await AttendanceData.GetByMemberId(memberId);
        }

        public static async Task<Attendance?> Find(int attendanceId)
        {
            var dto = await AttendanceData.GetAttendanceById(attendanceId);

            if (dto != null)
                return new Attendance(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewAttendance();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateAttendance();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int attendanceId)
        {
            try
            {
                bool deleted = await AttendanceData.DeleteAttendance(attendanceId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.AttendanceDeleted);
        }

        public static async Task<(List<AttendanceDTO> Items, int TotalCount)> GetAttendancesPage(int pageNumber, int pageSize)
        {
            return await AttendanceData.GetAttendancesPage(pageNumber, pageSize);
        }

        public static async Task<bool> Exists(int attendanceId)
        {
            return await AttendanceData.Exists(attendanceId);
        }
    }
}
