using GMS.DataAccess.DatabaseContext;
using GMS.DataAccess.DTOs.AuditLog;
using Microsoft.EntityFrameworkCore;

namespace GMS.DataAccess.EntityData.AuditLog
{
    public static class AuditLogData
    {
        public static async Task<AuditLogDTO?> GetAuditLogById(int auditLogId)
        {
            using var context = new GymDbContext();

            var auditLog = await context.AuditLogs
                .Where(a => a.AuditLogID == auditLogId)
                .Select(a => new AuditLogDTO(
                    a.AuditLogID,
                    a.UserID,
                    a.ActionType,
                    a.TableName,
                    a.RecordID,
                    a.ActionDate,
                    a.Description
                ))
                .FirstOrDefaultAsync();

            return auditLog;
        }

        public static async Task<List<AuditLogDTO>> GetAllAuditLogs()
        {
            using var context = new GymDbContext();

            return await context.AuditLogs
                .OrderByDescending(a => a.ActionDate)
                .Select(a => new AuditLogDTO(
                    a.AuditLogID,
                    a.UserID,
                    a.ActionType,
                    a.TableName,
                    a.RecordID,
                    a.ActionDate,
                    a.Description
                ))
                .ToListAsync();
        }

        public static async Task<int> AddNewAuditLog(AuditLogDTO dto)
        {
            using var context = new GymDbContext();

            var auditLog = new Database.AuditLog
            {
                UserID = dto.UserID,
                ActionType = dto.ActionType,
                TableName = dto.TableName,
                RecordID = dto.RecordID,
                ActionDate = dto.ActionDate,
                Description = dto.Description
            };

            await context.AuditLogs.AddAsync(auditLog);
            await context.SaveChangesAsync();

            return auditLog.AuditLogID;
        }

        public static async Task<bool> UpdateAuditLog(AuditLogDTO dto)
        {
            using var context = new GymDbContext();

            var auditLog = await context.AuditLogs.FindAsync(dto.AuditLogID);

            if (auditLog == null)
                return false;

            auditLog.UserID = dto.UserID;
            auditLog.ActionType = dto.ActionType;
            auditLog.TableName = dto.TableName;
            auditLog.RecordID = dto.RecordID;
            auditLog.Description = dto.Description;

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> DeleteAuditLog(int auditLogId)
        {
            using var context = new GymDbContext();

            var auditLog = await context.AuditLogs
                .FirstOrDefaultAsync(a => a.AuditLogID == auditLogId);

            if (auditLog == null)
                return false;

            context.AuditLogs.Remove(auditLog);

            return await context.SaveChangesAsync() > 0;
        }

        public static async Task<bool> Exists(int auditLogId)
        {
            using var context = new GymDbContext();
            return await context.AuditLogs.AnyAsync(a => a.AuditLogID == auditLogId);
        }

        public static async Task<bool> IsValidUser(int userId)
        {
            using var context = new GymDbContext();
            return await context.Users.AnyAsync(u => u.UserID == userId);
        }

        public static async Task<(List<AuditLogDTO> Items, int TotalCount)> GetAuditLogsPage(int pageNumber, int pageSize)
        {
            using var context = new GymDbContext();

            var query = context.AuditLogs.AsQueryable();
            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.AuditLogID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => new AuditLogDTO(e.AuditLogID, e.UserID, e.ActionType, e.TableName, e.RecordID, e.ActionDate, e.Description))
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
