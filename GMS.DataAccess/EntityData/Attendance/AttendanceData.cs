using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.Attendance;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.Attendance
{
    public static class AttendanceData
    {
        public static async Task<AttendanceDTO?> GetAttendanceById(int attendanceId)
        {
            using var context = new GymDbContext();

            var attendance = await context.Attendances
                .Where(a => a.AttendanceID == attendanceId)
                .Select(a => new AttendanceDTO(
                    a.AttendanceID,
                    a.MemberID,
                    a.AttendanceDate,
                    a.AttendanceMethod
                ))
                .FirstOrDefaultAsync();

            return attendance;
        }

        public static async Task<List<AttendanceDTO>> GetAllAttendances()
        {
            using var context = new GymDbContext();

            return await context.Attendances
                .Select(a => new AttendanceDTO(
                    a.AttendanceID,
                    a.MemberID,
                    a.AttendanceDate,
                    a.AttendanceMethod
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewAttendance(AttendanceDTO dto)
        {
            using var context = new GymDbContext();

            var attendance = new Database.Attendance
            {
                MemberID = dto.MemberID,
                AttendanceDate = dto.AttendanceDate,
                AttendanceMethod = dto.AttendanceMethod
            };

            await context.Attendances.AddAsync(attendance);
            await context.SaveChangesAsync();

            return attendance.AttendanceID;
        }

        public static async Task<bool> UpdateAttendance(AttendanceDTO dto)
        {
            using var context = new GymDbContext();

            var attendance = await context.Attendances.FindAsync(dto.AttendanceID);

            if (attendance == null)
                return false;

            attendance.MemberID = dto.MemberID;
            attendance.AttendanceDate = dto.AttendanceDate;
            attendance.AttendanceMethod = dto.AttendanceMethod;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteAttendance(int attendanceId)
        {
            using var context = new GymDbContext();

            var attendance = await context.Attendances.FirstOrDefaultAsync(a => a.AttendanceID == attendanceId);

            if (attendance == null)
                return false;

            context.Attendances.Remove(attendance);
            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int attendanceId)
        {
            using var context = new GymDbContext();
            return await context.Attendances.AnyAsync(a => a.AttendanceID == attendanceId);
        }

        public static async Task<bool> IsValidMember(int memberId)
        {
            using var context = new GymDbContext();
            return await context.Members.AnyAsync(m => m.MemberID == memberId);
        }

        public static async Task<List<AttendanceDTO>> GetByMemberId(int memberId)
        {
            using var context = new GymDbContext();

            return await context.Attendances
                .Where(a => a.MemberID == memberId)
                .Select(a => new AttendanceDTO(
                    a.AttendanceID,
                    a.MemberID,
                    a.AttendanceDate,
                    a.AttendanceMethod
                ))
                .ToListAsync();
        }

        public static async Task<(List<AttendanceDTO> Items, int TotalCount)> GetAttendancesPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.Attendances.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.AttendanceID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new AttendanceDTO(e.AttendanceID, e.MemberID, e.AttendanceDate, e.AttendanceMethod))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
