using GMS.Business.Common;
using GMS.DataAccess.DTOs.AuditLog;
using GMS.DataAccess.EntityData.AuditLog;

namespace GMS.Business.Validation.AuditLog
{
    public static class AuditLogValidation
    {
        public static Result ValidateAddAuditLog(AuditLogDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.AuditLogDataRequired);

            if (dto.UserID <= 0)
                return Result.Fail(Messages.InvalidAuditLogID);

            if (string.IsNullOrWhiteSpace(dto.TableName))
                return Result.Fail(Messages.AuditLogDataRequired);

            if (dto.RecordID <= 0)
                return Result.Fail(Messages.InvalidAuditLogID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateAddAuditLogAsync(AuditLogDTO dto)
        {
            var basicValidation = ValidateAddAuditLog(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await AuditLogData.IsValidUser(dto.UserID))
                return Result.Fail(Messages.UserNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static Result ValidateUpdateAuditLog(AuditLogDTO dto)
        {
            if (dto == null)
                return Result.Fail(Messages.AuditLogDataRequired);

            if (dto.AuditLogID <= 0)
                return Result.Fail(Messages.InvalidAuditLogID);

            if (dto.UserID <= 0)
                return Result.Fail(Messages.InvalidUserID);

            if (string.IsNullOrWhiteSpace(dto.TableName))
                return Result.Fail(Messages.AuditLogDataRequired);

            if (dto.RecordID <= 0)
                return Result.Fail(Messages.InvalidAuditLogID);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateUpdateAuditLogAsync(AuditLogDTO dto)
        {
            var basicValidation = ValidateUpdateAuditLog(dto);
            if (!basicValidation.Success)
                return basicValidation;

            if (!await AuditLogData.Exists(dto.AuditLogID))
                return Result.Fail(Messages.AuditLogNotFound);

            if (!await AuditLogData.IsValidUser(dto.UserID))
                return Result.Fail(Messages.UserNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }

        public static async Task<Result> ValidateGetAuditLogAsync(int auditLogId)
        {
            if (auditLogId <= 0)
                return Result.Fail(Messages.InvalidAuditLogID);

            if (!await AuditLogData.Exists(auditLogId))
                return Result.Fail(Messages.AuditLogNotFound);

            return Result.Ok(Messages.ValidatePassed);
        }
    }
}
