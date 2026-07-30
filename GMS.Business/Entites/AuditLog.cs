using GMS.Business.Common;
using GMS.DataAccess.DTOs.AuditLog;
using GMS.DataAccess.EntityData.AuditLog;
using GMS.DataAccess.Global.Enums;

namespace GMS.Business.Entites
{
    public class AuditLog
    {
        public enMode Mode = enMode.AddNew;

        public int AuditLogID { get; set; }
        public int UserID { get; set; }
        public AuditActionType ActionType { get; set; }
        public string TableName { get; set; } = string.Empty;
        public int RecordID { get; set; }
        public DateTime ActionDate { get; set; }
        public string? Description { get; set; }

        public AuditLogDTO ALDTO
        {
            get { return new AuditLogDTO(AuditLogID, UserID, ActionType, TableName, RecordID, ActionDate, Description); }
        }

        private readonly AuditLogDTO? _OldAuditLogDTO;

        public AuditLog(AuditLogDTO dto, enMode cMode = enMode.AddNew)
        {
            AuditLogID = dto.AuditLogID;
            UserID = dto.UserID;
            ActionType = dto.ActionType;
            TableName = dto.TableName;
            RecordID = dto.RecordID;
            ActionDate = dto.ActionDate;
            Description = dto.Description;

            if (cMode == enMode.Update)
            {
                _OldAuditLogDTO = new AuditLogDTO(dto.AuditLogID, dto.UserID, dto.ActionType, dto.TableName, dto.RecordID, dto.ActionDate, dto.Description);
            }

            Mode = cMode;
        }

        private async Task<Result> _AddNewAuditLog()
        {
            try
            {
                AuditLogID = await AuditLogData.AddNewAuditLog(ALDTO);

                if (AuditLogID <= 0)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.AuditLogAdded, AuditLogID);
        }

        private async Task<Result> _UpdateAuditLog()
        {
            try
            {
                bool updated = await AuditLogData.UpdateAuditLog(ALDTO);

                if (!updated)
                    return Result.Fail(Messages.UpdateFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.AuditLogUpdated);
        }

        public static async Task<List<AuditLogDTO>> GetAllAuditLogs()
        {
            return await AuditLogData.GetAllAuditLogs();
        }

        public static async Task<AuditLog?> Find(int auditLogId)
        {
            var dto = await AuditLogData.GetAuditLogById(auditLogId);

            if (dto != null)
                return new AuditLog(dto, enMode.Update);

            return null;
        }

        public async Task<Result> Save()
        {
            Result result;

            switch (Mode)
            {
                case enMode.AddNew:
                    result = await _AddNewAuditLog();
                    if (result.Success)
                        Mode = enMode.Update;
                    return result;

                case enMode.Update:
                    result = await _UpdateAuditLog();
                    return result;

                default:
                    return Result.Fail(Messages.InvalidOperation);
            }
        }

        public static async Task<Result> Delete(int auditLogId)
        {
            try
            {
                bool deleted = await AuditLogData.DeleteAuditLog(auditLogId);

                if (!deleted)
                    return Result.Fail(Messages.OperationFailed);
            }
            catch
            {
                return Result.Fail(Messages.ExceptionError);
            }

            return Result.Ok(Messages.AuditLogNotFound);
        }

        public static async Task<(List<AuditLogDTO> Items, int TotalCount)> GetAuditLogsPage(int pageNumber, int pageSize)
        {
            return await AuditLogData.GetAuditLogsPage(pageNumber, pageSize);
        }

        public static async Task<bool> Exists(int auditLogId)
        {
            return await AuditLogData.Exists(auditLogId);
        }
    }
}
