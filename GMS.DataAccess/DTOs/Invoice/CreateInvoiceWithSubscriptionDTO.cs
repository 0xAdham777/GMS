namespace GMS.DataAccess.DTOs.Invoice
{
    public class CreateInvoiceWithSubscriptionDTO
    {
        public int? PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }

        public int SubscriptionPlanID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
