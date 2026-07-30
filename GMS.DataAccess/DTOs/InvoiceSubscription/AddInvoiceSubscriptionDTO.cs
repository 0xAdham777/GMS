namespace GMS.DataAccess.DTOs.InvoiceSubscription
{
    public class AddInvoiceSubscriptionDTO
    {
        public int InvoiceID { get; set; }
        public int SubscriptionPlanID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
