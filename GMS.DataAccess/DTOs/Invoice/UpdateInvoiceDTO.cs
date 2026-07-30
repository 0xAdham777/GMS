namespace GMS.DataAccess.DTOs.Invoice
{
    public class UpdateInvoiceDTO
    {
        public int InvoiceID { get; set; }
        public int? PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
    }
}
