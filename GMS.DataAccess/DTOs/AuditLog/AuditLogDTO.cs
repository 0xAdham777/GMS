using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.DTOs.AuditLog
{
    public class AuditLogDTO
    {
        public int AuditLogID { get; set; }
        public int UserID { get; set; }
        public AuditActionType ActionType { get; set; }
        public string TableName { get; set; } = string.Empty;
        public int RecordID { get; set; }
        public DateTime ActionDate { get; set; }
        public string? Description { get; set; }

        public AuditLogDTO() { }

        public AuditLogDTO(int auditLogID, int userID, AuditActionType actionType,
            string tableName, int recordID, DateTime actionDate, string? description)
        {
            AuditLogID = auditLogID;
            UserID = userID;
            ActionType = actionType;
            TableName = tableName;
            RecordID = recordID;
            ActionDate = actionDate;
            Description = description;
        }
    }
}
