namespace GMS.DataAccess.DTOs.InvoiceSubscription
{
    public class UpdateInvoiceSubscriptionDTO
    {
        public int InvoiceSubscriptionID { get; set; }
        public int InvoiceID { get; set; }
        public int SubscriptionPlanID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
