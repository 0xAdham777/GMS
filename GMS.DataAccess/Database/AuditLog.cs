using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.Database
{
    public class AuditLog
    {
        public int AuditLogID { get; set; }
        public int UserID { get; set; }
        public AuditActionType ActionType { get; set; }
        public string TableName { get; set; } = string.Empty;
        public int RecordID { get; set; }
        public DateTime ActionDate { get; set; }
        public string? Description { get; set; }

        public User User { get; set; } = null!;
    }
}
