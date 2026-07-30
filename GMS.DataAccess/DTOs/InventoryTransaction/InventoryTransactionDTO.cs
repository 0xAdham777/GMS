using GMS.DataAccess.Global.Enums;

namespace GMS.DataAccess.DTOs.InventoryTransaction
{
    public class InventoryTransactionDTO
    {
        public int InventoryTransactionID { get; set; }
        public int ProductID { get; set; }
        public TransactionType TransactionType { get; set; }
        public int Quantity { get; set; }
        public DateTime TransactionDate { get; set; }
        public int CreatedByUserID { get; set; }
        public string? Notes { get; set; }

        public InventoryTransactionDTO() { }

        public InventoryTransactionDTO(int inventoryTransactionID, int productID, TransactionType transactionType,
            int quantity, DateTime transactionDate, int createdByUserID, string? notes)
        {
            InventoryTransactionID = inventoryTransactionID;
            ProductID = productID;
            TransactionType = transactionType;
            Quantity = quantity;
            TransactionDate = transactionDate;
            CreatedByUserID = createdByUserID;
            Notes = notes;
        }
    }
}
