using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.DTOs.AuditLog
{
    public class UpdateAuditLogDTO
    {
        public int AuditLogID { get; set; }
        public int UserID { get; set; }
        public AuditActionType ActionType { get; set; }
        public string TableName { get; set; } = string.Empty;
        public int RecordID { get; set; }
        public string? Description { get; set; }
    }
}
