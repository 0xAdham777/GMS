namespace GMS.DataAccess.DTOs.Invoice
{
    public class InvoiceDTO
    {
        public int InvoiceID { get; set; }
        public int? PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }

        public InvoiceDTO() { }

        public InvoiceDTO(int invoiceID, int? personID, int createdByUserID,
            DateTime invoiceDate, decimal totalAmount, decimal discountAmount)
        {
            InvoiceID = invoiceID;
            PersonID = personID;
            CreatedByUserID = createdByUserID;
            InvoiceDate = invoiceDate;
            TotalAmount = totalAmount;
            DiscountAmount = discountAmount;
        }
    }
}
