namespace GMS.DataAccess.DTOs.InvoiceSubscription
{
    public class InvoiceSubscriptionDTO
    {
        public int InvoiceSubscriptionID { get; set; }
        public int InvoiceID { get; set; }
        public int SubscriptionPlanID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public InvoiceSubscriptionDTO() { }

        public InvoiceSubscriptionDTO(int invoiceSubscriptionID, int invoiceID, int subscriptionPlanID,
            int quantity, decimal unitPrice)
        {
            InvoiceSubscriptionID = invoiceSubscriptionID;
            InvoiceID = invoiceID;
            SubscriptionPlanID = subscriptionPlanID;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }
}
