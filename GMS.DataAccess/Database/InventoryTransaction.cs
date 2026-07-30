using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.Database
{
    public class InventoryTransaction
    {
        public int InventoryTransactionID { get; set; }
        public int ProductID { get; set; }
        public TransactionType TransactionType { get; set; }
        public int Quantity { get; set; }
        public DateTime TransactionDate { get; set; }
        public int CreatedByUserID { get; set; }
        public string? Notes { get; set; }

        public Product Product { get; set; } = null!;
        public User CreatedByUser { get; set; } = null!;
    }
}
