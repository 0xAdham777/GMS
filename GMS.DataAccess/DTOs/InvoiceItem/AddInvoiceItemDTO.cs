namespace GMS.DataAccess.DTOs.InvoiceItem
{
    public class AddInvoiceItemDTO
    {
        public int InvoiceID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
