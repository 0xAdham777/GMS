namespace GMS.DataAccess.DTOs.InvoiceItem
{
    public class InvoiceItemDTO
    {
        public int InvoiceItemID { get; set; }
        public int InvoiceID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public InvoiceItemDTO() { }

        public InvoiceItemDTO(int invoiceItemID, int invoiceID, int productID, int quantity, decimal unitPrice)
        {
            InvoiceItemID = invoiceItemID;
            InvoiceID = invoiceID;
            ProductID = productID;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }
}
